using Infinity_Bank.Models.DTO;
using Infinity_Bank.Repository.TransactionRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Infinity_Bank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {

        private readonly ITransactionRepo _transactionrepo;

        public TransactionController(ITransactionRepo transactionrepo)
        {
            _transactionrepo = transactionrepo;
        }


        [HttpPost("transfer")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Transfer([FromBody] TransferRequestDto dto)
        {
            if (dto == null)
                return BadRequest(new { error = "Invalid request data." });

            try
            {
                // Extract UserId claim as int
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                    return Unauthorized(new { error = "User is not authenticated." });

                await _transactionrepo.Transfer(dto, userId);

                return Ok(new { message = "Transfer successful." });
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(new { error = argEx.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { error = "An unexpected error occurred." });
            }
        }

            [HttpPost("Deposit")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Deposit([FromBody] DepositDto dto)
        {
            try
            {
                var result = await _transactionrepo.Deposit(dto);
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("Withdraw")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Withdraw([FromBody] WithdrawDto dto)
        {
            try
            {
                var result = await _transactionrepo.Withdraw(dto);
                return Ok(new { message = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


    }
}
