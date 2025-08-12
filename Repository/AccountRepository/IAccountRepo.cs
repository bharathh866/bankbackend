using Infinity_Bank.Models.DTO.Accounts;
using Infinity_Bank.Models.DTO.AccountsDto;

namespace Infinity_Bank.Repository.AccountRepository
{
    public interface IAccountRepo
    {

        Task<AccountDto> CreateAccountAsync(CreateAccountDto dto, int userId);
        Task<List<AccountDto>> GetAccountsByUserAsync(int userId);
        Task<AccountDto> GetAccountByIdAsync(int accountId);

        Task<bool> ApproveAccountAsync(int accountId, bool isApproved);
        Task<bool> RequestAccountClosureAsync(int accountId, int userId);


    }
}
