using Infinity_Bank.Models;

namespace Infinity_Bank.Repository.LoanRepository
{
    public interface ILoanRepo
    {

        Task<IEnumerable<LoanType>> GetAllLoanTypesAsync();
        Task<LoanType?> GetLoanTypeByIdAsync(int loanTypeId);

        // Loan Methods
        Task<Loan> ApplyForLoanAsync(Loan loan);
        Task<IEnumerable<Loan>> GetLoansByUserAsync(int userId);
        Task<Loan?> GetLoanByIdAsync(int loanId);
    }
}
