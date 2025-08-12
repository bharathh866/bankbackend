using Infinity_Bank.Models;
using Infinity_Bank.Models.DTO;
using Infinity_Bank.Models.DTO.Accounts;
using Infinity_Bank.Models.DTO.AccountsDto;
using Infinity_Bank.Models.DTO.LoansDto;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Infinity_Bank.Repository.BankEmpRepository
{
    public class BankEmpRepo:IBankEmpRepo
    {

        private readonly BankDbContext _dbContext;

        public  BankEmpRepo(BankDbContext dbContext)
        {  
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<PendingAccountDto>> GetPendingAccounts()
        {
            var pendingacc = await _dbContext.Accounts.Where(
                i => i.IsApproved == false).Include(e=>e.User)
                .ToListAsync();
                                      

            var plist = pendingacc.Select(
                ea => new PendingAccountDto
                {
                    AccountId = ea.AccountId,
                    FullName=ea.User.FullName,
                    AccountNumber = ea.AccountNumber,
                    AccountType = ea.AccountType,
                    Balance = ea.Balance,
                    IFSCCode = ea.IFSCCode,
                    BranchName = ea.BranchName,
                    CreatedAt=ea.CreatedOn
                    
                });

            return plist;
        }
        public async Task<IEnumerable<TransactionDetailsDto>> AllTransactionDetails()
        {
            var transactionsuser = await _dbContext.Transactions.Include(t => t.Account)
                .ThenInclude(a => a.User).OrderByDescending(e => e.TransactionDate).ToListAsync();

            var translist = transactionsuser.Select(
                tr => new TransactionDetailsDto
                {
                    TransactionId = tr.TransactionId,
                    FullName = tr.Account.User.FullName,
                    FromAccountNumber = tr.Account.AccountNumber,
                    ToAccountNumber = tr.Account.AccountNumber,
                    TransactionType = tr.TransactionType,
                    Amount = tr.Amount,
                    TransactionDate = tr.TransactionDate

                });
            return translist;
        }
        public async Task<string> ApproveAccount(int accountId)
        {
            var account = await _dbContext.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId);

            if (account == null)
                return "Account not found.";

            if (account.IsApproved)
                return "Account is already approved.";

            account.IsApproved = true;
            account.IsActive = true;
        

            await _dbContext.SaveChangesAsync();

            return $"Account {account.AccountNumber} approved successfully.";
        }


        public async Task<string> ApproveRejectAccountDeletion(int accountId)
        {
            var acc = await _dbContext.Accounts.FirstOrDefaultAsync(a => a.AccountId == accountId && a.IsDeleteRequested);

            if (acc == null)
            {
                return "Account not found";
            }
            acc.IsDeleted = true;
            await _dbContext.SaveChangesAsync();

            return $"Account {acc.AccountNumber} deleted successfully";
        }
        public async Task<List<AccountDto>> GetAllDeletionRequests()
        {
            return await _dbContext.Accounts

                .Where(a=>a.IsDeleteRequested && a.IsDeleted == false)
                .Select(a=> new AccountDto
                {
                    AccountId = a.AccountId,
                    Name = a.User.FullName,
                    AccountNumber = a.AccountNumber,
                    AccountType = a.AccountType,
                    Balance = a.Balance,
                    IFSCCode=a.IFSCCode,
                    BranchName = a.BranchName,
                }
                )
                .ToListAsync();

         
        }
        public async Task<bool> ApproveLoanAsync(int loanId, bool isApproved)
        {
            var loan = await _dbContext.Loans.FirstOrDefaultAsync(l => l.LoanId == loanId && !l.IsDeleted);
            if (loan == null) return false;

            loan.Status = isApproved ? "Approved" : "Rejected";

            if (isApproved)
                loan.ApprovedOn = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<LoanDto>> GetLoansByStatusAsync(string status)
        {
            return await _dbContext.Loans
                .Include(l => l.LoanType)
                .Where(l => l.Status == status && !l.IsDeleted)
                .Select(l => new LoanDto
                {
                    LoanId = l.LoanId,
                    UserId = l.UserId,
                    Amount = l.Amount,
                    InterestRate = l.InterestRate,
                    Duration = l.Duration,
                    Status = l.Status,
                    CreatedOn = l.CreatedOn,
                    ApprovedOn = l.ApprovedOn,
                    LoanType = new LoanTypeDto
                    {
                        LoanTypeId = l.LoanType.LoanTypeId,
                        LoanName = l.LoanType.LoanName,
                        InterestRate = l.LoanType.InterestRate,
                        TenureInMonths = l.LoanType.TenureInMonths
                    }
                })
                .ToListAsync();
        }



    }
}
