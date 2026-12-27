using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsDAL.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public List<Product> Products { get; set; } = new List<Product>();
    }
}