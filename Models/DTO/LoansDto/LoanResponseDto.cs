namespace Infinity_Bank.Models.DTO.LoansDto
{
    public class LoanResponseDto
    {

        public int LoanId { get; set; }
        public string LoanName { get; set; }
        public decimal Amount { get; set; }
        public decimal InterestRate { get; set; }
        public int Duration { get; set; }
        public string Status { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
