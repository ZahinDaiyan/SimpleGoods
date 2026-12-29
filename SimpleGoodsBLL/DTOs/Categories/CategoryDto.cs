using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsBAL.DTOs.Categories
{
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } 

        [MaxLength(300)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
