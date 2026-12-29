using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleGoodsBLL.DTOs.Categories
{
    public class SaveCategoryDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [StringLength(300)]
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
