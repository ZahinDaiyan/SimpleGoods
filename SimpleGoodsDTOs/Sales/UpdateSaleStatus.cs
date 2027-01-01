using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsDTOs.Sales
{
    public class UpdateSaleStatusDto
    {
        [Required]
        [StringLength(30)]
        public string Status { get; set; } 
    }
}
