using System.Collections.Generic;

namespace Infinity_Bank.Models.DTO.UsersDto
{
    public class LoginRequestDto
    {
        public string Email { get; set; }
        public string Password { get; set; }  // For login request only

        
    }
}
