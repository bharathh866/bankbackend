
using Infinity_Bank.Models;
using Infinity_Bank.Models.DTO;
using Infinity_Bank.Repositories;
using Infinity_Bank.Repository.AdminRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Infinity_Bank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminRepo _adminRepo;

        public AdminController(IAdminRepo adminRepo)
        {
            _adminRepo = adminRepo;
        }

        // GET: api/admin/users
        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<UserReadDto>>> GetAllUsers()
        {
            var users = await _adminRepo.GetAllActiveUsersAsync() ?? new List<User>();
            var dtoList = users.Select(u => new UserReadDto
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Roles = u.Roles,
                PhoneNumber = u.PhoneNumber,
                Address = u.Address,
                Gender = u.Gender,
                DateOfBirth = u.DateOfBirth,
                IsDeleted = u.IsDeleted,
                IsApproved = u.IsApproved
            }).ToList();

            return Ok(dtoList);
        }

        // POST: api/admin/users
        [HttpPost("users")]
        public async Task<ActionResult<UserReadDto>> CreateUser(CreateUserDto dto)
        {
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Password = dto.Password,
                Roles = dto.Roles,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                IsApproved = dto.IsApproved
            };

            await _adminRepo.CreateUserAsync(user);

            var resultDto = new UserReadDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Roles = user.Roles,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                Gender = user.Gender,
                DateOfBirth = user.DateOfBirth,
                IsDeleted = user.IsDeleted,
                IsApproved = user.IsApproved
            };

            return CreatedAtAction(nameof(GetAllUsers), new { id = user.UserId }, resultDto);
        }

        // PUT: api/admin/users/{id}
        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUserDto dto)
        {
            if (id != dto.UserId)
                return BadRequest("ID mismatch");

            var existingUser = await _adminRepo.GetUserByIdAsync(id);
            if (existingUser == null) return NotFound();

            existingUser.FullName = dto.FullName;
            existingUser.Email = dto.Email;
            existingUser.Roles = dto.Roles;
            existingUser.PhoneNumber = dto.PhoneNumber;
            existingUser.Address = dto.Address;
            existingUser.Gender = dto.Gender;
            existingUser.DateOfBirth = dto.DateOfBirth;
            existingUser.IsApproved = dto.IsApproved;

            bool updated = await _adminRepo.UpdateUserAsync(existingUser);
            if (!updated) return NotFound();

            return NoContent();
        }

        // DELETE: api/admin/users/{id} (soft delete)
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            bool result = await _adminRepo.DeactivateUserAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }


        [HttpGet("pending-bank-employees")]
        [Authorize(Roles = "Admin")]
        public IActionResult PendingBankEmployees()
        {
            var employees = _adminRepo.GetPendingBankEmployees();
            return Ok(employees);
        }

        [HttpPost("approve-employee/{userId}")]
        [Authorize(Roles = "Admin")]
        public IActionResult ApproveEmployee(int userId)
        {
            _adminRepo.ApproveEmployee(userId);
            return Ok("Employee approved.");
        }
    }
}
