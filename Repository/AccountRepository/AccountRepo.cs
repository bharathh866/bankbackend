using Infinity_Bank.Models;
using Infinity_Bank.Models.DTO.Accounts;
using Infinity_Bank.Models.DTO.AccountsDto;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
namespace Infinity_Bank.Repository.AccountRepository
{
    public class AccountRepo : IAccountRepo
    {
        private readonly BankDbContext _dbContext;

        public AccountRepo(BankDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<AccountDto> CreateAccountAsync(CreateAccountDto dto, int userId)
        {
            // Generate unique account number function (adjust as needed)
            string GenerateAccountNumber() =>
               Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();

            var account = new Account
            {
                AccountType = dto.AccountType,
                BranchName = dto.BranchName,
                IFSCCode = dto.IFSCCode,
                AccountNumber = GenerateAccountNumber(),
                Balance = 0m,
                UserId = userId,
                CreatedOn = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false,
                IsApproved = false // New accounts await approval
            };

            _dbContext.Accounts.Add(account);
            await _dbContext.SaveChangesAsync();

            return new AccountDto
            {
                AccountId = account.AccountId,
                AccountType = account.AccountType,
                AccountNumber = account.AccountNumber,
                BranchName = account.BranchName,
                IFSCCode = account.IFSCCode,
                Balance = account.Balance,
                IsActive = account.IsActive,
                IsApproved = account.IsApproved,
                CreatedOn = account.CreatedOn
            };
        }

        public async Task<List<AccountDto>> GetAccountsByUserAsync(int userId)
        {
            return await _dbContext.Accounts
                .Where(a => a.UserId == userId && !a.IsDeleted)
                .Select(a => new AccountDto
                {
                    AccountId = a.AccountId,
                    AccountType = a.AccountType,
                    AccountNumber = a.AccountNumber,
                    BranchName = a.BranchName,
                    IFSCCode = a.IFSCCode,
                    Balance = a.Balance,
                    IsActive = a.IsActive,
                    IsApproved = a.IsApproved,
                    CreatedOn = a.CreatedOn
                })
                .ToListAsync();
        }

        public async Task<AccountDto> GetAccountByIdAsync(int accountId)
        {
            var account = await _dbContext.Accounts
                .Where(a => a.AccountId == accountId && !a.IsDeleted)
                .Select(a => new AccountDto
                {
                    AccountId = a.AccountId,
                    AccountType = a.AccountType,
                    AccountNumber = a.AccountNumber,
                    BranchName = a.BranchName,
                    IFSCCode = a.IFSCCode,
                    Balance = a.Balance,
                    IsActive = a.IsActive,
                    IsApproved = a.IsApproved,
                    CreatedOn = a.CreatedOn
                })
                .FirstOrDefaultAsync();

            return account;
        }

        public async Task<bool> ApproveAccountAsync(int accountId, bool isApproved)
        {
            var account = await _dbContext.Accounts.FindAsync(accountId);
            if (account == null || account.IsDeleted)
                return false;

            account.IsApproved = isApproved;
            if (!isApproved)
                account.IsActive = false;

            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RequestAccountClosureAsync(int accountId, int userId)
        {
            var account = await _dbContext.Accounts
                .Where(a => a.AccountId == accountId && a.UserId == userId && a.IsActive && !a.IsDeleted)
                .FirstOrDefaultAsync();

            if (account == null)
                return false;

            // For example, mark IsActive false as closure request
            account.IsActive = false;
            // Or you may maintain a separate flag for requested closure
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}

