using Infinity_Bank.Repository.AdminRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Infinity_Bank.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminRepo _adminrepo;

        public AdminController(IAdminRepo adminrepo)
        {
            _adminrepo = adminrepo;
        }

        [HttpPut("approve/{userId}")]
        public async Task<IActionResult> ApproveUser(int userId)
        {
            try
            {
                var result = await _adminrepo.ApproveUser(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

}
