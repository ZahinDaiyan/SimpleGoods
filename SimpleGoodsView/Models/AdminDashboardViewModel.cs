using SimpleGoodsBAL.DTOs.Sales;

namespace SimpleGoodsView.Models
{
    public class AdminDashboardViewModel
    {
        public SalesDashboardDto Dashboard { get; set; } = new();
        public decimal? UsdToBdtRate { get; set; }
        public decimal? TotalRevenueBdt => UsdToBdtRate.HasValue ? Dashboard.TotalRevenue * UsdToBdtRate.Value : null;
    }
}