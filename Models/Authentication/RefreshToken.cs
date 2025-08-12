using System.ComponentModel.DataAnnotations;

namespace Infinity_Bank.Models.Authentication
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public string Email { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
