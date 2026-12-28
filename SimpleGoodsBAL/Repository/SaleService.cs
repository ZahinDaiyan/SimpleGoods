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

        public SaleResponseDto? CreateSale (CreateSaleDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                return null;

            var userExists = _context.Users
                .FirstOrDefault(u => u.UserId == dto.UserId);
            if (userExists == null)
                return null;

            var groupedItems = dto.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            var productIds = groupedItems.Select(i => i.ProductId).ToList();
            var products = _context.Products
                .Where(p => productIds.Contains(p.ProductId) && p.IsActive)
                .ToDictionary(p => p.ProductId);

            decimal totalAmount = 0m;
            var saleItems = new List<SaleItem>();

            foreach (var item in groupedItems)
            {
                if (item.Quantity <= 0)
                    return null;

                if (!products.TryGetValue(item.ProductId, out var product))
                    return null;

                if (product.StockQuantity < item.Quantity)
                    return null;

                product.StockQuantity -= item.Quantity;
                product.UpdatedAt = DateTime.Now;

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
                SaleDate = DateTime.Now,
                TotalAmount = totalAmount,
                Status = "Pending",
                SaleItems = saleItems
            };

            _context.Sales.Add(sale);
            _context.SaveChanges();

            return GetSaleById(sale.SaleId);
        }

        public List<SaleResponseDto> GetAllSales ()
        {
            var sales = _context.Sales
                .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .OrderByDescending(s => s.SaleDate)
                .ToList();

            return sales.Select(MapToResponseDto).ToList();
        }

        public List<SaleResponseDto> GetSalesByUser(int userId)
        {
            var sales = _context.Sales
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .Include(s => s.User)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .OrderByDescending(s => s.SaleDate)
                .ToList();

            return sales.Select(MapToResponseDto).ToList();
        }

        public SaleResponseDto? GetSaleById (int saleId)
        {
            var sale = _context.Sales
                .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .FirstOrDefault(s => s.SaleId == saleId);

            return sale == null ? null : MapToResponseDto(sale);
        }

        public bool UpdateStatus(int saleId, string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus) || !AllowedStatuses.Contains(newStatus))
                return false;

            var sale = _context.Sales
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .FirstOrDefault(s => s.SaleId == saleId);

            if (sale == null)
                return false;

            // Normalize casing (e.g. "cancelled" -> "Cancelled")
            var normalizedStatus = AllowedStatuses.First(s => s.Equals(newStatus, StringComparison.OrdinalIgnoreCase));

            if (sale.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase) &&
                !normalizedStatus.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                return false;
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
                        item.Product.UpdatedAt = DateTime.Now;
                    }
                }
            }

            sale.Status = normalizedStatus;
            _context.SaveChanges();
            return true;
        }

        public SalesDashboardDto GetDashboard(int lowStockThreshold = 10)
        {
            var totalRevenue = _context.Sales
                .Where(s => s.Status != "Cancelled")
                .Sum(s => (decimal?)s.TotalAmount) ?? 0m;

            var totalOrders = _context.Sales.Count();

            var ordersByStatus = _context.Sales
                .GroupBy(s => s.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Status, x => x.Count);

            var topSellingProducts = _context.SaleItems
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
                .ToList();

            var lowStockProducts = _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive && p.StockQuantity <= lowStockThreshold)
                .OrderBy(p => p.StockQuantity)
                .Select(p => new LowStockProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.Name,
                    StockQuantity = p.StockQuantity
                })
                .ToList();

            var recentSalesEntities = _context.Sales
                .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.SaleItems)
                    .ThenInclude(si => si.Product)
                .OrderByDescending(s => s.SaleDate)
                .Take(5)
                .ToList();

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