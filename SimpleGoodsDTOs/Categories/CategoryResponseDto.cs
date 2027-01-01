using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsBLL.DTOs.Categories
{
    public class CategoryResponseDto
    {
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } 

        [StringLength(300)]
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
