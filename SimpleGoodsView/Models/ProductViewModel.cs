using Microsoft.AspNetCore.Http;
using SimpleGoodsBLL.DTOs.Categories;
using SimpleGoodsView.Attributes;
using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsView.Models
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(300)]
        public string? ImageUrl { get; set; }

        [AllowedImageExtensions(new[] { ".jpg", ".jpeg", ".png", ".webp" })]
        [MaxFileSize(2 * 1024 * 1024)]
        public IFormFile? ImageFile { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
        public int StockQuantity { get; set; }

        public bool IsActive { get; set; } = true;

        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }

        // For the dropdown in Add/Edit views
        public List<CategoryResponseDto> Categories { get; set; } = new();
    }
}