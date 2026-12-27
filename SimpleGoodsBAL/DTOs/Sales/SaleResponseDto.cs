namespace SimpleGoodsBAL.DTOs.Sales
{
    public class SaleResponseDto
    {
        public int SaleId { get; set; }
        public int UserId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<SaleItemResponseDto> Items { get; set; } = new();
    }
}