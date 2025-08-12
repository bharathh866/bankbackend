using Infinity_Bank.Repository.BankEmpRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Infinity_Bank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankEmpController : ControllerBase
    {
        public readonly IBankEmpRepo _BankEmpRepo;


        public BankEmpController(IBankEmpRepo bankEmpRepo)
        {
            _BankEmpRepo = bankEmpRepo;
            

        } 
        [HttpGet("PendingAccounts")]
        [Authorize(Roles = "BankEmployee")]
        public async Task<IActionResult> GetPendingAccounts()
        {
            var pendingAccounts = await _BankEmpRepo.GetPendingAccounts();

            if (!pendingAccounts.Any())
                return NotFound("No pending account requests.");

            return Ok(pendingAccounts);
        }


        [HttpGet("admin/all-transactions")]
        [Authorize(Roles ="BankEmployee")]
        public async Task<IActionResult> GetAllTransAllTransactionsUser()
        {
            var result = await _BankEmpRepo.AllTransactionDetails();
            return Ok(result);
        }


        [HttpPut("Approve/{accountId}")]
        [Authorize(Roles = "BankEmployee")]
        public async Task<IActionResult> ApproveAccount(int accountId)
        {
            var result = await _BankEmpRepo.ApproveAccount(accountId);
            return Ok(result);
        }
        [HttpGet("PendingDeletionRequests")]
        [Authorize(Roles = "BankEmployee")]


        public async Task<IActionResult> GetAccountDeletionRequests()
        {
            var accdelreq=await _BankEmpRepo.GetAllDeletionRequests();
            return Ok(accdelreq);
        }

        [HttpPut ("ApproveDeletion/{accountId}")]
        [Authorize(Roles = "BankEmployee")]

        public async Task<IActionResult> ApproveAccountDeletion(int accountId)
        {
               var accdel=await _BankEmpRepo.ApproveRejectAccountDeletion(accountId);
               return Ok(accdel);
        }
    }

}
