
using Infinity_Bank.Models;
using Infinity_Bank.Models.DTO;
using  Infinity_Bank.Models.DTO.Accounts;
using Infinity_Bank.Models.DTO.AccountsDto;
namespace Infinity_Bank.Repository.BankEmpRepository
{
    public interface IBankEmpRepo
    {


        Task<IEnumerable<PendingAccountDto>> GetPendingAccounts();  


        Task<IEnumerable<TransactionDetailsDto>> AllTransactionDetails();

        Task<string> ApproveAccount(int accountId);

        Task<string> ApproveRejectAccountDeletion(int accountId);

        Task<List<AccountDto>> GetAllDeletionRequests();
        Task<bool> ApproveLoanAsync(int loanId, bool isApproved);
        Task<IEnumerable<Loan>> GetLoansByStatusAsync(string status);
    }
}
