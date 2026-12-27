using SimpleGoodsBAL.DTOs.Sales;

namespace SimpleGoodsBAL.Repository
{
    public interface ISaleService
    {
        Task<(SaleResponseDto? Sale, string? Error)> CreateSaleAsync(CreateSaleDto dto);
        Task<List<SaleResponseDto>> GetAllSalesAsync();
        Task<List<SaleResponseDto>> GetSalesByUserAsync(int userId);
        Task<SaleResponseDto?> GetSaleByIdAsync(int saleId);
        Task<(bool Success, string? Error)> UpdateStatusAsync(int saleId, string newStatus);
        Task<SalesDashboardDto> GetDashboardAsync(int lowStockThreshold = 10);
    }
}
