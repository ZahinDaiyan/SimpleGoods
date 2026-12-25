using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsView.Models
{
    public class CreateRoleViewModel
    {
        [Required]
        public string RoleName { get; set; } = string.Empty;
    }
}
