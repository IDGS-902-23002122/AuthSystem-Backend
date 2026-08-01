using Authentication.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.API.Controllers
{
    [ApiController]
    [Route("api/roles")]
    [Authorize(Roles = "Administrador")]
    public class RolesController : ControllerBase
    {
        private readonly IUserService _service;
        public RolesController(IUserService service)
        {
            _service = service;
        }
        [HttpPost("{userId}/{role}")]
        public async Task<IActionResult> Assign(string userId, string role)
        {
            return Ok(await _service.AssignRoleAsync(userId, role));
        }
    }
}
