using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleGoodsBAL.DTOs.Auth
{
    public class RegisterUserDto
    {
        public string UserName { get; set; }
        public string EmailAddress { get; set; } 
        public string Password { get; set; }
    }
}
