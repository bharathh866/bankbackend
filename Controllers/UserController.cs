using Infinity_Bank.Models;
using Infinity_Bank.Models.DTO.UsersDto;
using Infinity_Bank.Repository.UserRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Infinity_Bank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserRepo _userService;

        public UserController(IUserRepo userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserDto registerdto)
        {
            var newuser = await _userService.RegisterUser(registerdto);
            
            return Ok(newuser);
        }

        //[HttpGet("{id}")]
        //public async Task<IActionResult> GetUserById(int id)
        //{
        //    var user = await _userService.GetUserById(id);

        //    if (user == null) {

        //        return NotFound("User not found");
        //}
        //    return Ok(user);

        //}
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

        

    }
}