using Infinity_Bank.Models.DTO.UsersDto;
using Infinity_Bank.Repository.UserRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Infinity_Bank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepo _userRepo;

        public AuthController(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            var loginResult = await _userRepo.LoginUserAsync(loginRequest);
            if (loginResult == null)
                return Unauthorized(new { message = "Invalid email or password." });

            return Ok(loginResult); // loginResult is LoginResponseDto
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/dashboard")]
        public IActionResult AdminDashboard() => Ok("Welcome to the Admin Dashboard.");

        [Authorize(Roles = "BankEmployee")]
        [HttpGet("employee/dashboard")]
        public IActionResult EmployeeDashboard() => Ok("Welcome to the Bank Employee Dashboard.");

        [Authorize(Roles = "Customer")]
        [HttpGet("customer/profile")]
        public IActionResult CustomerProfile() => Ok("Welcome to your profile.");
    }
}
