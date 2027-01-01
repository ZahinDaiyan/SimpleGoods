using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsBLL.DTOs.Sales
{
    public class LowStockProductDto
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(150)]
        public string ProductName { get; set; } 

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }
    }
}

