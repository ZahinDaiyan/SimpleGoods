using Microsoft.EntityFrameworkCore;
using SimpleGoodsBAL.DTOs.Sales;
using SimpleGoodsDAL.Data;
using SimpleGoodsDAL.Models;

namespace SimpleGoodsBAL.Repository
{
    public class SaleService : ISaleService
    {
        private readonly AppDbContext _context;
        private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "Pending", "Confirmed", "Shipped", "Delivered", "Cancelled"
        };

        public SaleService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(SaleResponseDto? Sale, string? Error)> CreateSaleAsync(CreateSaleDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                return (null, "Cart cannot be empty.");

            var userExists = await _context.Users.AnyAsync(u => u.UserId == dto.UserId);
            if (!userExists)
                return (null, "User not found.");

            // Combine duplicate ProductId rows if any were sent
            var groupedItems = dto.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            var productIds = groupedItems.Select(i => i.ProductId).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.ProductId) && p.IsActive)
                .ToDictionaryAsync(p => p.ProductId);

            decimal totalAmount = 0m;
            var saleItems = new List<SaleItem>();

            foreach (var item in groupedItems)
            {
                if (!products.TryGetValue(item.ProductId, out var product))
                    return (null, $"Product with ID {item.ProductId} was not found or is inactive.");

                if (product.StockQuantity < item.Quantity)
                    return (null, $"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}, requested: {item.Quantity}.");

                // Deduct stock and snapshot live price server-side
                product.StockQuantity -= item.Quantity;
                product.UpdatedAt = DateTime.UtcNow;

                var lineTotal = product.Price * item.Quantity;
                totalAmount += lineTotal;

                saleItems.Add(new SaleItem
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
            }

            var sale = new Sale
            {
                UserId = dto.UserId,
                SaleDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                Status = "Pending",
                SaleItems = saleItems
            };

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            var createdSale = await GetSaleByIdAsync(sale.SaleId);
            return (createdSale, null);
        }

        public async Task<List<SaleResponseDto>> GetAllSalesAsync()
        {
            var sales = await _context.Sales
                .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();

            return sales.Select(MapToResponseDto).ToList();
        }

        public async Task<List<SaleResponseDto>> GetSalesByUserAsync(int userId)
        {
            var sales = await _context.Sales
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .Include(s => s.User)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .OrderByDescending(s => s.SaleDate)
                .ToListAsync();

            return sales.Select(MapToResponseDto).ToList();
        }

        public async Task<SaleResponseDto?> GetSaleByIdAsync(int saleId)
        {
            var sale = await _context.Sales
                .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .FirstOrDefaultAsync(s => s.SaleId == saleId);

            return sale == null ? null : MapToResponseDto(sale);
        }

        public async Task<(bool Success, string? Error)> UpdateStatusAsync(int saleId, string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus) || !AllowedStatuses.Contains(newStatus))
                return (false, $"Invalid status. Allowed values: {string.Join(", ", AllowedStatuses)}.");

            var sale = await _context.Sales
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .FirstOrDefaultAsync(s => s.SaleId == saleId);

            if (sale == null)
                return (false, "Sale not found.");

            // Normalize casing (e.g. "cancelled" -> "Cancelled")
            var normalizedStatus = AllowedStatuses.First(s => s.Equals(newStatus, StringComparison.OrdinalIgnoreCase));

            if (sale.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) &&
                !normalizedStatus.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Cannot reopen a cancelled order.");
            }

            // Restore stock if transitioning TO Cancelled
            if (!sale.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) &&
                normalizedStatus.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var item in sale.SaleItems)
                {
                    if (item.Product != null)
                    {
                        item.Product.StockQuantity += item.Quantity;
                        item.Product.UpdatedAt = DateTime.UtcNow;
                    }
                }
            }

            sale.Status = normalizedStatus;
            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<SalesDashboardDto> GetDashboardAsync(int lowStockThreshold = 10)
        {
            var totalRevenue = await _context.Sales
                .Where(s => s.Status != "Cancelled")
                .SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;

            var totalOrders = await _context.Sales.CountAsync();

            var ordersByStatus = await _context.Sales
                .GroupBy(s => s.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            var topSellingProducts = await _context.SaleItems
                .Where(si => si.Sale != null && si.Sale.Status != "Cancelled")
                .GroupBy(si => new { si.ProductId, ProductName = si.Product != null ? si.Product.Name : "Unknown" })
                .Select(g => new TopSellingProductDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    TotalQuantitySold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice)
                })
                .OrderByDescending(x => x.TotalQuantitySold)
                .Take(5)
                .ToListAsync();

            var lowStockProducts = await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive && p.StockQuantity <= lowStockThreshold)
                .OrderBy(p => p.StockQuantity)
                .Select(p => new LowStockProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.Name,
                    StockQuantity = p.StockQuantity
                })
                .ToListAsync();

            var recentSalesEntities = await _context.Sales
                .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .OrderByDescending(s => s.SaleDate)
                .Take(5)
                .ToListAsync();

            return new SalesDashboardDto
            {
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                OrdersByStatus = ordersByStatus,
                TopSellingProducts = topSellingProducts,
                LowStockProducts = lowStockProducts,
                RecentSales = recentSalesEntities.Select(MapToResponseDto).ToList()
            };
        }

        private static SaleResponseDto MapToResponseDto(Sale sale)
        {
            return new SaleResponseDto
            {
                SaleId = sale.SaleId,
                UserId = sale.UserId,
                CustomerName = sale.User?.UserName ?? "Unknown",
                CustomerEmail = sale.User?.EmailAddress ?? string.Empty,
                SaleDate = sale.SaleDate,
                TotalAmount = sale.TotalAmount,
                Status = sale.Status,
                Items = sale.SaleItems.Select(si => new SaleItemResponseDto
                {
                    SaleItemId = si.SaleItemId,
                    ProductId = si.ProductId,
                    ProductName = si.Product?.Name ?? "Unknown",
                    Quantity = si.Quantity,
                    UnitPrice = si.UnitPrice
                }).ToList()
            };
        }
    }
}