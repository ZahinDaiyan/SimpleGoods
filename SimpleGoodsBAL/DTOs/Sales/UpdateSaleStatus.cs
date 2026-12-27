using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsBAL.DTOs.Sales
{
    public class UpdateSaleStatusDto
    {
        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = string.Empty;
    }
}