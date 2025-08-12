using Infinity_Bank.Models;
using Infinity_Bank.Models.DTO.UsersDto;

namespace Infinity_Bank.Repository.UserRepository
{
    public interface IUserRepo
    {



        Task<string> RegisterUser(RegisterUserDto registerdto);
        //Task< UserDto> GetUserById(int id);

        Task<LoginResponseDto> LoginUserAsync(LoginRequestDto loginDto);

        Task<bool> AccountCloseRequest(int AccountId);

    }
}
