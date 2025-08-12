namespace Infinity_Bank.Models.DTO
{
    public class TransferRequestDto
    {
        public int FromAccountId { get; set; }            
        public string ToAccountNumber { get; set; }      
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}
