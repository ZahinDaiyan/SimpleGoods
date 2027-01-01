using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsBLL.DTOs.Sales
{
    public class SaleResponseDto
    {
        public int SaleId { get; set; }
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } 

        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; }
        public DateTime SaleDate { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; }

        [Required]
        [MinLength(1)]
        public List<SaleItemResponseDto> Items { get; set; } = new();
    }
}
