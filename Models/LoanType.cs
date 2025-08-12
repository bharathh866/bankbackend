using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Infinity_Bank.Models
{
    public class LoanType
    {
        [Key]
        public int LoanTypeId { get; set; }

        [Required]
        public string LoanName { get; set; } // e.g., "Home Loan", "Car Loan"
        [Precision(5, 2)]
        public decimal InterestRate { get; set; }
        public int TenureInMonths { get; set; }

        public bool IsDeleted { get; set; } = false;

        public ICollection<Loan>? Loans { get; set; }
    }
}
