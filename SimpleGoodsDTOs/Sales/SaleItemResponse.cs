using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsBLL.DTOs.Sales
{
    public class SaleItemResponseDto
    {
        public int SaleItemId { get; set; }
        public int ProductId { get; set; }

        [Required]
        [StringLength(150)]
        public string ProductName { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }
        public decimal LineTotal
        {
            get
            {
                return Quantity * UnitPrice;
            }
        }
    }
}
