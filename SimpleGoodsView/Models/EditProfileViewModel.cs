using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsView.Models
{
    public class EditProfileViewModel
    {
        [Required]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;
    }
}
