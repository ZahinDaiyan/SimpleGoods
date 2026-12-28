using SimpleGoodsBAL.DTOs.Sales;

namespace SimpleGoodsBAL.Repository
{
    public interface ISaleService
    {
        List<SaleResponseDto> GetAllSales ();
        SaleResponseDto CreateSale (CreateSaleDto dto);
        List<SaleResponseDto> GetSalesByUser (int userId);
        SaleResponseDto? GetSaleById (int saleId);
        bool  UpdateStatus (int saleId, string newStatus);
        SalesDashboardDto GetDashboard (int lowStockThreshold = 10);
    }
}
