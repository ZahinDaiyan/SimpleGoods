using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsView.Models
{
    public class EditProfileViewModel
    {
        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;
    }
}
