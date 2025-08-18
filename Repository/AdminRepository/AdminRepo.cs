
using Infinity_Bank.Models;
using Infinity_Bank.Repository.AdminRepository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infinity_Bank.Repositories
{
    public class AdminRepo : IAdminRepo
    {
        private readonly BankDbContext _context;

        public AdminRepo(BankDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllActiveUsersAsync()
        {
            return await _context.Users
                .Where(u => !u.IsDeleted)
                .ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
        }

        public async Task CreateUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            if (!_context.Users.Any(u => u.UserId == user.UserId))
                return false;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return false;

            user.IsDeleted = true;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }
        public IEnumerable<User> GetPendingBankEmployees()
        {
            return _context.Users
                .Where(u => u.Roles.Contains("BankEmployee") && !u.IsApproved && !u.IsDeleted)
                .ToList();
        }

        public void ApproveEmployee(int userId)
        {
            var user = _context.Users.Find(userId);
            if (user != null && user.Roles.Contains("BankEmployee"))
            {
                user.IsApproved = true;
                _context.SaveChanges();
            }
        }
        }
}
