using Infinity_Bank.Models;
using Infinity_Bank.Models.DTO.TransactionsDto;
using Infinity_Bank.Models.DTO.UsersDto;
using Infinity_Bank.Repository.UserRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Infinity_Bank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserRepo _userService;
        private readonly BankDbContext _dbContext;
        public UserController(IUserRepo userService, BankDbContext dbContext)
        {
            _userService = userService;
            _dbContext = dbContext;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserDto registerdto)
        {
            var newuser = await _userService.RegisterUser(registerdto);
            
            return Ok(newuser);
        }

        [HttpPut("RequestDeletion/{accountId}")]
        public async Task<IActionResult>RequestAccountDelete(int accountId)
        {
            var account=await _userService.AccountCloseRequest(accountId);

            if (!account)
            {
                return NotFound("Account not found or closed");
            }

            return Ok("Account Delete requested ");

        }

        
        [HttpGet("my/transactions")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetMyTransactions(
       int accountId, DateTime? from = null, DateTime? to = null)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
       

            var transactions = await _userService.GetTransactionsForAccountAsync(accountId, from, to);
            return Ok(transactions);
        }


        [HttpGet("accounts")]
        public async Task<IActionResult> GetMyAccounts()
        {
           
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            if (!int.TryParse(userIdClaim.Value, out int userId))
                return Unauthorized();

          
            var accounts = await _userService.GetAccountsByUserIdAsync(userId);

            
            return Ok(accounts);
        }
    }
    }