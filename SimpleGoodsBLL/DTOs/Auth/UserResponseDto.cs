using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace SimpleGoodsBLL.DTOs.Auth
{
    public class UserResponseDto
    {
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new List<string>();
        public string? Token { get; set; }
    }
}