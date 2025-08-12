using System.ComponentModel.DataAnnotations;

namespace Infinity_Bank.Models.DTO
{
    public class Login
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }

}
