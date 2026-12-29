using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsView.Models
{
    public class CartItemViewModel
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        public string? ImageUrl { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int MaxStock { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
