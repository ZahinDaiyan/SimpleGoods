using Microsoft.EntityFrameworkCore;
using SimpleGoodsBAL.DTOs.Products;
using SimpleGoodsDAL.Data;
using SimpleGoodsDAL.Models;

namespace SimpleGoodsBAL.Repository
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public List<ProductResponseDto> GetAll()
        {
            var data = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .Select(p => new ProductResponseDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    IsActive = p.IsActive,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : null,
                    CreatedAt = p.CreatedAt
                })
                .ToList();

                return data;
        }

        public List<ProductResponseDto> GetByCategory(int categoryId)
        {
            var data = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.CategoryId == categoryId)
                .Select(p => new ProductResponseDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    IsActive = p.IsActive,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : null,
                    CreatedAt = p.CreatedAt
                })
                .ToList();
                return data;
        }

        public ProductResponseDto? GetById(int id)
        {
            var data = _context.Products
                .Include(p => p.Category)
                .Where(p => p.ProductId == id)
                .Select(p => new ProductResponseDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    IsActive = p.IsActive,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : null,
                    CreatedAt = p.CreatedAt
                })
                .FirstOrDefault();
                return data;
        }

        public ProductResponseDto Create(SaveProductDto dto, int? createdByUserId = null)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                IsActive = dto.IsActive,
                CategoryId = dto.CategoryId,
                CreatedByUserId = createdByUserId,
                CreatedAt = DateTime.Now
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            string? categoryName = null;
            if (product.CategoryId.HasValue)
            {
                categoryName = _context.Categories
                    .Where(c => c.CategoryId == product.CategoryId.Value)
                    .Select(c => c.Name)
                    .FirstOrDefault();
            }

            return new ProductResponseDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                IsActive = product.IsActive,
                CategoryId = product.CategoryId,
                CategoryName = categoryName,
                CreatedAt = product.CreatedAt
            };
        }

        public bool Update(int id, SaveProductDto dto)
        {
            var product = _context.Products.Find(id);
            if (product == null)
                return false;

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.ImageUrl = dto.ImageUrl;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.IsActive = dto.IsActive;
            product.CategoryId = dto.CategoryId;
            product.UpdatedAt = DateTime.Now;

            _context.Products.Update(product);
            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var product = _context.Products.FirstOrDefault(x => x.ProductId == id);
            if (product == null)
                return false;

            product.IsActive = false;
            product.UpdatedAt = DateTime.Now;
            _context.SaveChanges();
            return true;
        }
    }
}
