using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SimpleGoodsBLL.DTOs.Products;
using SimpleGoodsDAL.Data;
using SimpleGoodsDAL.Models;

namespace SimpleGoodsBLL.Repository
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ProductService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public List<ProductResponseDto> GetAll()
        {
            var data = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive)
                .ToList();

            return _mapper.Map<List<ProductResponseDto>>(data);
        }

        public List<ProductResponseDto> GetByCategory(int categoryId)
        {
            var data = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.CategoryId == categoryId)
                .ToList();

            return _mapper.Map<List<ProductResponseDto>>(data);
        }

        public ProductResponseDto? GetById(int id)
        {
            var data = _context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductId == id);

            return data == null ? null : _mapper.Map<ProductResponseDto>(data);
        }

        public ProductResponseDto Create(SaveProductDto dto, int? createdByUserId = null)
        {
            var product = _mapper.Map<Product>(dto);
            product.CreatedByUserId = createdByUserId;
            product.CreatedAt = DateTime.Now;

            _context.Products.Add(product);
            _context.SaveChanges();

            var response = _mapper.Map<ProductResponseDto>(product);
            if (product.CategoryId.HasValue)
            {
                response.CategoryName = _context.Categories
                    .Where(c => c.CategoryId == product.CategoryId.Value)
                    .Select(c => c.Name)
                    .FirstOrDefault();
            }

            return response;
        }

        public bool Update(int id, SaveProductDto dto)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
                return false;

            _mapper.Map(dto, product);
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