using System.ComponentModel.DataAnnotations;
using SimpleGoodsDTOs.Attributes;

namespace SimpleGoodsView.Models
{
    public class RegisterViewModel
    {
        [Required]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [StrongPassword]
        public string Password { get; set; } = string.Empty;
    }
}
