using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Transactions;

namespace Infinity_Bank.Models
{
    public class Account
    {
        [Key]
        public int AccountId { get; set; }

        [Required]
        public string AccountType { get; set; } // "Savings", "Current", etc.

        [Required]
        public string AccountNumber { get; set; }

        public string IFSCCode { get; set; }
       
        public string BranchName { get; set; }

        [Precision(18, 2)]
        public decimal Balance { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;
        public bool IsApproved { get; set; } = false;
        public DateTime CreatedOn { get; set; }

        public bool IsDeleteRequested { get; set; } = false;

        public DateTime? DeleteRequestedOn { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }

        public ICollection<Transaction>? Transactions { get; set; }
    }


}
