using Infinity_Bank.Models;

namespace Infinity_Bank.Repository.AdminRepository
{
    public interface IAdminRepo
    {

        Task<IEnumerable<User>> GetAllActiveUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task CreateUserAsync(User user);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeactivateUserAsync(int id);

        IEnumerable<User> GetPendingBankEmployees();
        void ApproveEmployee(int userId);

    }
}
