using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleGoodsBAL.DTOs.Auth
{
    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string EmailAddress { get; set; } 
        public List<string> Roles { get; set; } = new List<string>();
    }
}
