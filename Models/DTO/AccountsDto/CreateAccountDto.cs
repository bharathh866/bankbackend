namespace Infinity_Bank.Models.DTO.Accounts
{
    public class CreateAccountDto
    {
               
          
            public string AccountType { get; set; }
            public decimal Balance { get; set; }

            public string IFSCCode { get; set; }

            public string BranchName { get; set; }
           public DateTime CreatedAt { get; set; }

         public int UserId { get; set; }


    }
}
