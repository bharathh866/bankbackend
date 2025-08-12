using Infinity_Bank.Models;
using Infinity_Bank.Models.Authentication;
using Infinity_Bank.Models.DTO.UsersDto;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace Infinity_Bank.Repository.UserRepository
{
    public class UserRepo:IUserRepo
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
        //public async Task<UserDto> GetUserById(int id)
        //{
        //    var user = await _dbContext.Users.FindAsync(id);

        //    if (user == null)
        //    {
        //        return null;

        //    }
        //        return new UserDto
        //        {
        //            UserId = user.UserId,
        //            Name = user.FullName,
        //            Email = user.Email
        //        };

            
        //}
        public async Task<string> RegisterUser(RegisterUserDto userdto)
        {
            // Check if user with email exists
            var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == userdto.Email);
            if (existingUser != null)
            {
                throw new Exception("User with this email already exists.");
            }

            // Normalize roles: if no roles sent, default to ["Customer"]
            var roles = (userdto.Roles != null && userdto.Roles.Any())
                        ? userdto.Roles.Select(r => r.Trim()).Distinct().ToList()
                        : new List<string> { "Customer" };

            // Determine if the user is bank employee based on roles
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
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email && u.Password==loginDto.Password);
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
                UserName=user.FullName
            };
        }
        public async Task<bool> AccountCloseRequest(int AccountId)
        {
            var account =await _dbContext.Accounts.FirstOrDefaultAsync(a=>a.AccountId == AccountId &&!a.IsDeleted);


            if (account == null )
            {
                return false;
            }
            account.IsDeleteRequested = true;
            await _dbContext.SaveChangesAsync();
            return true;

        }
        private string GenerateJwtToken(User user)
        {
            var authClaims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
            foreach (var role in user.Roles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Issuer"],
                expires: DateTime.UtcNow.AddHours(2),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



    }
}
