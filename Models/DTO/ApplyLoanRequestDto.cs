namespace Infinity_Bank.Models.DTO
{
    public class ApplyLoanRequestDto
    {
        public int UserId { get; set; }
        public int LoanTypeId { get; set; }
        public decimal Amount { get; set; }
    }
}
