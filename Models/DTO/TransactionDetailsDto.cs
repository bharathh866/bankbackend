namespace Infinity_Bank.Models.DTO
{
    public class TransactionDetailsDto
    {
        public int TransactionId { get; set; }
        public string FullName { get;set; }
        public string TransactionType { get;set; }
        public DateTime TransactionDate { get; set; }
         public decimal Amount { get;set; }
        public string FromAccountNumber { get; set; }
        public string? ToAccountNumber { get; set; }

   

    }
}
