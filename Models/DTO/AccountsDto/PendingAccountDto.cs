namespace Infinity_Bank.Models.DTO.AccountsDto
{
    public class PendingAccountDto
    {
        public int AccountId { get; set; }
        public string FullName { get; set; }    
        public string AccountNumber { get; set; }
        public string AccountType { get; set; }
        public decimal Balance { get; set; }

        public string IFSCCode { get; set; }

        public string BranchName { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
