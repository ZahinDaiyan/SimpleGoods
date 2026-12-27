using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsBAL.DTOs.Sales
{
    public class CreateSaleDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Cart cannot be empty.")]
        public List<SaleItemRequestDto> Items { get; set; } = new();
    }
}