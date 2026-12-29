using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsView.Models
{
    public class UserViewModel
    {
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
    }
}
