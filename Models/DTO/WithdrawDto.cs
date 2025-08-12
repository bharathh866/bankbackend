namespace Infinity_Bank.Models.DTO
{
    public class WithdrawDto
    {
        public string AccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

}
