using Infinity_Bank.Models.DTO.Accounts;
using Infinity_Bank.Repository.AccountRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Infinity_Bank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly IAccountRepo _accountRepo;

        public AccountController(IAccountRepo accountRepo)
        {
            _accountRepo = accountRepo;
        }


        // Create new account (customer only)
        [HttpPost("create")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            int userId = int.Parse(userIdClaim.Value);
            var account = await _accountRepo.CreateAccountAsync(dto, userId);

            return CreatedAtAction(nameof(GetAccountById), new { id = account.AccountId }, account);
        }

        // Get all accounts of logged in user
        [HttpGet("myaccounts")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetMyAccounts()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            int userId = int.Parse(userIdClaim.Value);
            var accounts = await _accountRepo.GetAccountsByUserAsync(userId);
            return Ok(accounts);
        }

        // Get account by Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccountById(int id)
        {
            var account = await _accountRepo.GetAccountByIdAsync(id);
            if (account == null)
                return NotFound();

            // Authorization: optionally check that requesting user owns account or has permissions

            return Ok(account);
        }

        // Approve or reject an account (BankEmployee role)
        [HttpPut("approve")]
        [Authorize(Roles = "BankEmployee")]
        public async Task<IActionResult> ApproveAccount([FromQuery] int accountId, [FromQuery] bool approve)
        {
            bool success = await _accountRepo.ApproveAccountAsync(accountId, approve);
            if (!success)
                return NotFound();

            return NoContent();
        }

        // Request account closure (Customer)
        [HttpPut("close-request/{id}")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> RequestAccountClosure(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            int userId = int.Parse(userIdClaim.Value);
            bool success = await _accountRepo.RequestAccountClosureAsync(id, userId);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
 
