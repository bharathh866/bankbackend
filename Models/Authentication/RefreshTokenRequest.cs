using System.ComponentModel.DataAnnotations;

namespace Infinity_Bank.Models.Authentication
{
    public class RefreshTokenRequest
    {
        [Required]
        public string RefreshToken { get; set; }
    }
}
