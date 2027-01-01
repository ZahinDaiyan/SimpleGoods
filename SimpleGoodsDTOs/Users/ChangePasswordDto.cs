using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using SimpleGoodsDTOs.Attributes;
using System.Text;
using System.Threading.Tasks;

namespace SimpleGoodsDTOs.Users
{
    public class ChangePasswordDto
    {
        [Required]
        public string CurrentPassword { get; set; } 

        [Required]
        [StrongPassword]
        public string NewPassword { get; set; } 
    }
}
