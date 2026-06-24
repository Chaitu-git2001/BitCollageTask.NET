using BitCollageTask.DTOs;
using BitCollageTask.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BitCollageTask.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            var (success, message, employeeId) = await _authService.RegisterAsync(dto);
            if (!success)
            {
                return BadRequest(message);
            }

            return Ok(new { message, employeeId });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            var (success, message, response) = await _authService.LoginAsync(dto);
            if (!success)
            {
                return Unauthorized(message);
            }

            return Ok(response);
        }

        [HttpPost("seed")]
        public async Task<IActionResult> Seed()
        {
            await _authService.SeedAsync();
            return Ok("Database seeded successfully.");
        }
    }
}
