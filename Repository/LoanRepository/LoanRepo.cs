using Infinity_Bank.Models;
using Microsoft.EntityFrameworkCore;

namespace Infinity_Bank.Repository.LoanRepository
{
    public class LoanRepo:ILoanRepo

    {
        private readonly BankDbContext _dbContext;

        public LoanRepo(BankDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<LoanType>> GetAllLoanTypesAsync()
        {
            return await _dbContext.LoanTypes
                .Where(lt => !lt.IsDeleted)
                .ToListAsync();
        }

        public async Task<LoanType?> GetLoanTypeByIdAsync(int loanTypeId)
        {
            return await _dbContext.LoanTypes
                .FirstOrDefaultAsync(lt => lt.LoanTypeId == loanTypeId && !lt.IsDeleted);
        }

        // Loans
        public async Task<Loan> ApplyForLoanAsync(Loan loan)
        {
            _dbContext.Loans.Add(loan);
            await _dbContext.SaveChangesAsync();
            return loan;
        }

        public async Task<IEnumerable<Loan>> GetLoansByUserAsync(int userId)
        {
            return await _dbContext.Loans
                .Include(l => l.LoanType)
                .Where(l => l.UserId == userId && !l.IsDeleted)
                .OrderByDescending(l => l.CreatedOn)
                .ToListAsync();
        }

        public async Task<Loan?> GetLoanByIdAsync(int loanId)
        {
            return await _dbContext.Loans
                .Include(l => l.LoanType)
                .FirstOrDefaultAsync(l => l.LoanId == loanId && !l.IsDeleted);
        }

    }
}
