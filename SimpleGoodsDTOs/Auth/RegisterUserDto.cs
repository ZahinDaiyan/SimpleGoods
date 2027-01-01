using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using SimpleGoodsDTOs.Attributes;
using System.Text;
using System.Threading.Tasks;

namespace SimpleGoodsDTOs.Auth
{
    public class RegisterUserDto
    {
        [Required]
        [StringLength(100)]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } 

        [Required]
        [StrongPassword]
        public string Password { get; set; }
    }
}
