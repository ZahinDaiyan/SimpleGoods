using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsBLL.DTOs.Sales
{
    public class UpdateSaleStatusDto
    {
        [Required]
        [StringLength(30)]
        public string Status { get; set; } 
    }
}
