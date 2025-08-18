namespace Infinity_Bank.Models.DTO.TransactionsDto
{
    public class TransactionDto
    {
        public int TransactionId { get; set; }
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; } // Deposit, Withdraw, Transfer
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public string ToAccountNumber { get; set; }
        public decimal BalanceAfter { get; set; }
    }
}
