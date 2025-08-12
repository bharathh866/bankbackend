using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Infinity_Bank.Models
{
    public class LoanRepayment
    {
        [Key]
        public int RepaymentId { get; set; }

        [Required]
        public int LoanId { get; set; }
        public Loan Loan { get; set; }

        [Required]
        [Precision(18, 2)]
        public decimal AmountPaid { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public string? PaymentMode { get; set; } // "Online", "Cash", etc.

   
    }

}
