using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infinity_Bank.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        public string TransactionType { get; set; } // "Deposit", "Withdraw", "Transfer"

        [Required]
        [Precision(18, 2)]
        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string? Description { get; set; }

        public string? ToAccountNumber { get; set; }

        [Required]
        public int AccountId { get; set; }
        public Account Account { get; set; }
    }

}
