namespace Infinity_Bank.Models.DTO.LoansDto
{
    public class LoanTypeDto
    {

        public int LoanTypeId { get; set; }
        public string LoanName { get; set; }
        public decimal InterestRate { get; set; }
        public int TenureInMonths { get; set; }
    }
}
