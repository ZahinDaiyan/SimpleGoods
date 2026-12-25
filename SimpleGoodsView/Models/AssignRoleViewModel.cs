using System.ComponentModel.DataAnnotations;

namespace SimpleGoodsView.Models
{
    public class AssignRoleViewModel
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int RoleId { get; set; }
    }
}
