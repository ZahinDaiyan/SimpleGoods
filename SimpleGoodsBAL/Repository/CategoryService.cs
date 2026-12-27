using Microsoft.EntityFrameworkCore;
using SimpleGoodsBAL.DTOs.Categories;
using SimpleGoodsDAL.Data;
using SimpleGoodsDAL.Models;

namespace SimpleGoodsBAL.Repository
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public List<CategoryResponseDto> GetAll()
        {
            return _context.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .Select(c => new CategoryResponseDto
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    Description = c.Description,
                    IsActive = c.IsActive
                })
                .ToList();
        }

        public CategoryResponseDto? GetById(int id)
        {
            return _context.Categories
                .AsNoTracking()
                .Where(c => c.CategoryId == id)
                .Select(c => new CategoryResponseDto
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    Description = c.Description,
                    IsActive = c.IsActive
                })
                .FirstOrDefault();
        }

        public CategoryResponseDto Create(SaveCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = dto.IsActive
            };

            _context.Categories.Add(category);
            _context.SaveChanges();

            return new CategoryResponseDto
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive
            };
        }

        public bool Update(int id, SaveCategoryDto dto)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
                return false;

            category.Name = dto.Name;
            category.Description = dto.Description;
            category.IsActive = dto.IsActive;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null)
                return false;

            category.IsActive = false;
            _context.SaveChanges();
            return true;
        }
    }
}