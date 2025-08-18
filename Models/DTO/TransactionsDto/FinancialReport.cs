namespace Infinity_Bank.Models.DTO.TransactionsDto
{
    public class FinancialReport
    {

        public decimal TotalDeposits { get; set; }
        public decimal TotalWithdrawals { get; set; }
        public decimal TotalTransfers { get; set; }
        public decimal AverageBalance { get; set; }
    }
}
