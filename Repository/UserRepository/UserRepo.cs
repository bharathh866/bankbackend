using Infinity_Bank.Models;
using Infinity_Bank.Models.Authentication;
using Infinity_Bank.Models.DTO.AccountsDto;
using Infinity_Bank.Models.DTO.TransactionsDto;
using Infinity_Bank.Models.DTO.UsersDto;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace Infinity_Bank.Repository.UserRepository
{
    public class UserRepo : IUserRepo
    {
        private readonly BankDbContext _dbContext;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;

        public UserRepo(BankDbContext dbContext, IConfiguration config, IPasswordHasher<User> passwordHasher, ITokenService tokenService)
        {
            _dbContext = dbContext;
            _config = config;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }
     
        public async Task<string> RegisterUser(RegisterUserDto userdto)
        {
       
            var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == userdto.Email);
            if (existingUser != null)
            {
                throw new Exception("User with this email already exists.");
            }

       
            var roles = (userdto.Roles != null && userdto.Roles.Any())
                        ? userdto.Roles.Select(r => r.Trim()).Distinct().ToList()
                        : new List<string> { "Customer" };

            bool isBankEmployee = roles.Contains("BankEmployee");
            bool isAdmin = roles.Contains("Admin");

            var user = new User
            {
                FullName = userdto.Name,
                Gender = userdto.Gender,
                PhoneNumber = userdto.Phone,
                Address = userdto.Address,
                Email = userdto.Email,
                Password = userdto.Password,
                DateOfBirth = userdto.DateOfBirth,
                Roles = roles,

                IsApproved = !isBankEmployee,
                IsDeleted = false
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            if (isBankEmployee)
                return "Bank employee registration submitted. Awaiting admin approval.";

            if (isAdmin)
                return "Administrator account registration submitted. Awaiting approval.";

            return "Customer registration successful.";
        }

        public async Task<LoginResponseDto> LoginUserAsync(LoginRequestDto loginDto)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email && u.Password == loginDto.Password);
            if (user == null)
                return null;

            //var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.Password, loginDto.Password);
            //if (verifyResult == PasswordVerificationResult.Failed)
            //    return null;

            if (!user.IsApproved)
                throw new Exception("User not approved yet.");

            var accessToken = _tokenService.GenerateJwtToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken(user);

            return new LoginResponseDto
            {
                Email = user.Email,
                Roles = user.Roles?.ToList() ?? new List<string>(),
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                UserName = user.FullName
            };
        }
        public async Task<bool> AccountCloseRequest(int AccountId)
        {
            var account = await _dbContext.Accounts.FirstOrDefaultAsync(a => a.AccountId == AccountId && !a.IsDeleted);


            if (account == null)
            {
                return false;
            }
            account.IsDeleteRequested = true;
            await _dbContext.SaveChangesAsync();
            return true;

        }
        public async Task<IEnumerable<AcDto>> GetAccountsByUserIdAsync(int userId)
        {
            // If you have an Account entity linked to UserId
            return await _dbContext.Accounts
                .Where(a => a.UserId == userId && !a.IsDeleted)
                .Select(a => new AcDto
                {
                    AccountId = a.AccountId,
                    AccountNumber = a.AccountNumber,
                    AccountType = a.AccountType
                })
                .ToListAsync();
        }


      
        public async Task<IEnumerable<TransactionDto>> GetTransactionsForAccountAsync(
     int accountId, DateTime? from = null, DateTime? to = null)
        {
            var query = _dbContext.Transactions
                .Where(t => t.AccountId == accountId);

            if (from.HasValue)
            {
                var fromDateTime = from.Value.Date;
                query = query.Where(t => t.TransactionDate >= fromDateTime);
            }
            if (to.HasValue)
            {
                var toDateTime = to.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(t => t.TransactionDate <= toDateTime);
            }

            return await query
                .OrderByDescending(t => t.TransactionDate)
                .Select(t => new TransactionDto
                {
                    TransactionId = t.TransactionId,
                    TransactionType = t.TransactionType,
                    Amount = t.Amount,
                    TransactionDate = t.TransactionDate,
                    Description = t.Description,
                    ToAccountNumber = t.ToAccountNumber
                })
                .ToListAsync();
        }




    }


}

