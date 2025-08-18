using Infinity_Bank.Models;
using Infinity_Bank.Models.DTO.AccountsDto;
using Infinity_Bank.Models.DTO.TransactionsDto;
using Infinity_Bank.Models.DTO.UsersDto;

namespace Infinity_Bank.Repository.UserRepository
{
    public interface IUserRepo
    {



        Task<string> RegisterUser(RegisterUserDto registerdto);
        //Task< UserDto> GetUserById(int id);

        Task<LoginResponseDto> LoginUserAsync(LoginRequestDto loginDto);

        Task<bool> AccountCloseRequest(int AccountId);

        //Task<AccountStatementDto> GetAccountStatementAsync(int accountId, DateTime from, DateTime to);

        Task<IEnumerable<TransactionDto>> GetTransactionsForAccountAsync(int accountId, DateTime? from = null, DateTime? to = null);

        Task<IEnumerable<AcDto>> GetAccountsByUserIdAsync(int userId);
    }
}
