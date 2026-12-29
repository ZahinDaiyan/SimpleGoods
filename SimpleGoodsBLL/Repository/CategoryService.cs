using AutoMapper;
using SimpleGoodsBLL.DTOs.Categories;
using SimpleGoodsDAL.Data;
using SimpleGoodsDAL.Models;

namespace SimpleGoodsBLL.Repository
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CategoryService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public List<CategoryResponseDto> GetAll()
        {
            var categories = _context.Categories
                .Where(c => c.IsActive)
                .ToList();

            return _mapper.Map<List<CategoryResponseDto>>(categories);
        }

        public CategoryResponseDto? GetById(int id)
        {
            var category = _context.Categories
                .FirstOrDefault(c => c.CategoryId == id);

            return category == null ? null : _mapper.Map<CategoryResponseDto>(category);
        }

        public CategoryResponseDto Create(SaveCategoryDto dto)
        {
            var category = _mapper.Map<Category>(dto);

            _context.Categories.Add(category);
            _context.SaveChanges();

            return _mapper.Map<CategoryResponseDto>(category);
        }

        public bool Update(int id, SaveCategoryDto dto)
        {
            var category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
                return false;

            _mapper.Map(dto, category);
            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.CategoryId == id);

            if (category == null)
                return false;

            category.IsActive = false;
            _context.SaveChanges();
            return true;
        }
    }
}