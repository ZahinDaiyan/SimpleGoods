using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsBLL.DTOs.Sales
{ 

  public class TopSellingProductDto
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int TotalQuantitySold { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalRevenue { get; set; }
    }
}
  
