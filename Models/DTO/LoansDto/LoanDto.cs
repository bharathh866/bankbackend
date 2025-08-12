namespace Infinity_Bank.Models.DTO.LoansDto
{
    public class LoanDto
    {
        public int LoanId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public float InterestRate { get; set; }
        public int Duration { get; set; }
        public string Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public LoanTypeDto LoanType { get; set; }
    }
}
