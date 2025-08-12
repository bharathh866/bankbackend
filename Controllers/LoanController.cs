using Infinity_Bank.Models;
using Infinity_Bank.Models.DTO.LoansDto;
using Infinity_Bank.Repository.LoanRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Infinity_Bank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class LoanController : ControllerBase
    {

        private readonly ILoanRepo _loanRepo;

        public LoanController(ILoanRepo loanRepo)
        {
            _loanRepo = loanRepo;
        }
      
        [HttpGet("types")]
        public async Task<IActionResult> GetLoanTypes()
        {
            var loanTypes = await _loanRepo.GetAllLoanTypesAsync();
            return Ok(loanTypes);
        }


        [HttpPost("apply")]
        public async Task<IActionResult> ApplyForLoan([FromBody] LoanApplicationDto dto)
        {
     
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var loanType = await _loanRepo.GetLoanTypeByIdAsync(dto.LoanTypeId);
            if (loanType == null) return BadRequest("Invalid loan type selected");

            var loan = new Loan
            {
                UserId = userId,
                LoanTypeId = dto.LoanTypeId,
                Amount = dto.Amount,
                InterestRate = (float)loanType.InterestRate,
                Duration = loanType.TenureInMonths,
                Status = "Pending",
                CreatedOn = DateTime.UtcNow
            };

            var createdLoan = await _loanRepo.ApplyForLoanAsync(loan);
            return Ok(new { Message = "Loan application submitted", LoanId = createdLoan.LoanId });
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyLoans()
        {
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var loans = await _loanRepo.GetLoansByUserAsync(userId);

            var response = loans.Select(l => new LoanResponseDto
            {
                LoanId = l.LoanId,
                LoanName = l.LoanType.LoanName,
                Amount = l.Amount,
                InterestRate = (decimal)l.InterestRate,
                Duration = l.Duration,
                Status = l.Status,
                CreatedOn = l.CreatedOn
            });

            return Ok(response);
        }
    }



}
