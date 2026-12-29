namespace SimpleGoodsBAL.DTOs.Sales
{
    public class SalesDashboardDto
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public Dictionary<string, int> OrdersByStatus { get; set; } = new();
        public List<TopSellingProductDto> TopSellingProducts { get; set; } = new();
        public List<LowStockProductDto> LowStockProducts { get; set; } = new();
        public List<SaleResponseDto> RecentSales { get; set; } = new();
    }

}
