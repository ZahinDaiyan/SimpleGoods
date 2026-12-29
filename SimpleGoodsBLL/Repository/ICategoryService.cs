using SimpleGoodsBAL.DTOs.Categories;

namespace SimpleGoodsBAL.Repository
{
    public interface ICategoryService
    {
        List<CategoryResponseDto> GetAll();
        CategoryResponseDto? GetById(int id);
        CategoryResponseDto Create(SaveCategoryDto dto);
        bool Update(int id, SaveCategoryDto dto);
        bool Delete(int id);
    }
}