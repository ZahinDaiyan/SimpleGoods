using SimpleGoodsBAL.DTOs.Products;

namespace SimpleGoodsBAL.Repository
{
    public interface IProductService
    {
        List<ProductResponseDto> GetAll();
        List<ProductResponseDto> GetByCategory(int categoryId);
        ProductResponseDto? GetById(int id);
        ProductResponseDto Create(SaveProductDto dto, int? createdByUserId = null);
        bool Update(int id, SaveProductDto dto);
        bool Delete(int id);
    }
}