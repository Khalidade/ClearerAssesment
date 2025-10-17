using ClearerAssesment.DTOs;
using ClearerAssesment.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClearerAssesment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        [Produces("application/json")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if(!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _auth.RegisterAsync(request);
                return Ok(new { status = true, message = "user registered" });
            }
            catch(InvalidOperationException ioe)
            {
                return Conflict(new { status = false, message = ioe.Message });
            }
        }

        [HttpPost("login")]
        [Produces("application/json")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var resp = await _auth.LoginAsync(request);
                return Ok(new { status = true, message = "Authenticated", data = resp, code = "200" });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new { status = false, message = "Invalid credentials" });
            }
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            var username = User.FindFirst("username")?.Value;
            return Ok(new { status = true, message = "Hello", user = username });
        }
    }
}
