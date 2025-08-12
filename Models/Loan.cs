using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infinity_Bank.Models
{
    public class Loan
    {
        [Key]
        public int LoanId { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }

        [Required]
        public int LoanTypeId { get; set; }
        public LoanType LoanType { get; set; }

        [Required]
        [Precision(18, 2)]
        public decimal Amount { get; set; }

        [Required]
        public float InterestRate { get; set; }

        [Required]
        public int Duration { get; set; } // in months

        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Closed

        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? ApprovedOn { get; set; }
        public DateTime? RepaidOn { get; set; }

        public bool IsDeleted { get; set; } = false;

        public ICollection<LoanRepayment> Repayments { get; set; }
    }

}
