namespace Infinity_Bank.Models.DTO.AccountsDto
{
    public class AccountDto
    {
        public int AccountId { get; set; }

        public string Name { get; set; }
        public string AccountType { get; set; }
        public string AccountNumber { get; set; }
        public string IFSCCode { get; set; }
        public string BranchName { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
