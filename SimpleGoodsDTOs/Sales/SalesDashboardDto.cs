using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsBLL.DTOs.Sales
{
    public class SalesDashboardDto
    {
        [Range(0, double.MaxValue)]
        public decimal TotalRevenue { get; set; }

        [Range(0, int.MaxValue)]
        public int TotalOrders { get; set; }
        public Dictionary<string, int> OrdersByStatus { get; set; } = new();
        public List<TopSellingProductDto> TopSellingProducts { get; set; } = new();
        public List<LowStockProductDto> LowStockProducts { get; set; } = new();
        public List<SaleResponseDto> RecentSales { get; set; } = new();
    }

}
