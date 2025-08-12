using System.ComponentModel.DataAnnotations;
using System.Security.Principal;

namespace Infinity_Bank.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public List<string> Roles { get; set; } = new List<string> { "Customer" };


        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string? Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public bool IsDeleted { get; set; } = false;

        public bool IsApproved { get; set; } = false;


        public ICollection<Account>? Accounts { get; set; }
        public ICollection<Loan>? Loans { get; set; }
    }

}
