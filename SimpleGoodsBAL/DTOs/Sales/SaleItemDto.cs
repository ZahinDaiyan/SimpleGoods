using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsBAL.DTOs.Sales
{
    public class SaleItemRequestDto
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
    }
}