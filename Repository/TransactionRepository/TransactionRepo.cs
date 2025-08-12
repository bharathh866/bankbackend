using Infinity_Bank.Models;
using Infinity_Bank.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Infinity_Bank.Repository.TransactionRepository
{
    public class TransactionRepo:ITransactionRepo
    {
        private readonly BankDbContext _dbContext;
        public TransactionRepo(BankDbContext dbcontext)
        {
            _dbContext = dbcontext;
        }
        public async Task Transfer(TransferRequestDto request, int currentUserId)
        {
            if (request.Amount <= 0)
                throw new ArgumentException("Transfer amount must be greater than zero.");

            // Validate source account belongs to the current user and is active
            var fromAccount = await _dbContext.Accounts
                .FirstOrDefaultAsync(a => a.AccountId == request.FromAccountId && a.IsActive && a.UserId == currentUserId);

            if (fromAccount == null)
                throw new ArgumentException("Source account not found, inactive, or access denied.");

            if (fromAccount.Balance < request.Amount)
                throw new ArgumentException("Insufficient balance.");

            // Validate destination account exists and is active
            var toAccount = await _dbContext.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == request.ToAccountNumber && a.IsActive);

            if (toAccount == null)
                throw new ArgumentException("Destination account not found or inactive.");

            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                fromAccount.Balance -= request.Amount;
                toAccount.Balance += request.Amount;

                var debitTransaction = new Transaction
                {
                    TransactionType = "Debit",
                    Amount = request.Amount,
                    AccountId = fromAccount.AccountId,
                    ToAccountNumber = request.ToAccountNumber,
                    Description = request.Description ?? $"Transfer to {request.ToAccountNumber}",
                    TransactionDate = DateTime.UtcNow
                };

                var creditTransaction = new Transaction
                {
                    TransactionType = "Credit",
                    Amount = request.Amount,
                    AccountId = toAccount.AccountId,
                    ToAccountNumber = fromAccount.AccountNumber,
                    Description = request.Description ?? $"Received from {fromAccount.AccountNumber}",
                    TransactionDate = DateTime.UtcNow
                };

                _dbContext.Transactions.AddRange(debitTransaction, creditTransaction);

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<string> Deposit(DepositDto dto)
        {
            try
            {
                if (dto.Amount <= 0)
                    throw new ArgumentException("Deposit amount must be greater than zero.");

                var account = await _dbContext.Accounts.SingleOrDefaultAsync(a => a.AccountNumber == dto.AccountNumber);
                if (account == null || !account.IsApproved || account.IsDeleted)
                    throw new ArgumentException("Invalid account.");

                account.Balance += dto.Amount;

                var transaction = new Transaction
                {
                    TransactionType = "Deposit",
                    Amount = dto.Amount,
                    Description = dto.Description ?? "Amount deposited",
                    AccountId = account.AccountId
                };

                _dbContext.Transactions.Add(transaction);
                await _dbContext.SaveChangesAsync();

                return $"Deposit successful. New balance: {account.Balance}";
            }
            catch (ArgumentException argEx)
            {
           
                return $"Error: {argEx.Message}";
            }
            catch (Exception ex)
            {
               
                return "An error occurred while processing the deposit. Please try again later.";
            }
        }

        public async Task<string> Withdraw(WithdrawDto dto)
        {
            try
            {
                if (dto.Amount <= 0)
                    throw new ArgumentException("Amount must be greater than zero.");

                var account = await _dbContext.Accounts.SingleOrDefaultAsync(a => a.AccountNumber == dto.AccountNumber);
                if (account == null || !account.IsApproved || account.IsDeleted)
                    throw new ArgumentException("Invalid account.");

                if (account.Balance < dto.Amount)
                    throw new InvalidOperationException("Insufficient balance.");

                account.Balance -= dto.Amount;

                var transaction = new Transaction
                {
                    TransactionType = "Withdraw",
                    Amount = dto.Amount,
                    Description = dto.Description ?? "Amount withdrawn",
                    AccountId = account.AccountId
                };

                _dbContext.Transactions.Add(transaction);
                await _dbContext.SaveChangesAsync();

                return $"Withdrawal successful. Remaining balance: {account.Balance}";
            }
            catch (ArgumentException argEx)
            {
                return $"Error: {argEx.Message}";
            }
            catch (InvalidOperationException invOpEx)
            {
                return $"Error: {invOpEx.Message}";
            }
            catch (Exception ex)
            {
               
                return "An error occurred while processing the withdrawal. Please try again later.";
            }
        }


    }
}
