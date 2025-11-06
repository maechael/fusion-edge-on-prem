using BlazorDesktopApp.Dtos.User;
using BlazorDesktopApp.Models;
using BlazorDesktopApp.Services;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace BlazorDesktopApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly PrimaveraAuthService _authService;

        public UserController(PrimaveraAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/user/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserDto userDto)
        {
            if (string.IsNullOrWhiteSpace(userDto.Email) || string.IsNullOrWhiteSpace(userDto.Password))
                return BadRequest(new { message = "Email and password are required." });

            var user = await _authService.AuthenticateAsync(userDto.Email, userDto.Password);

            if (user == null)
                return Unauthorized(new { message = _authService.ErrorMessage ?? "Invalid Primavera credentials." });

            return Ok(new
            {
                message = "Login successful.",
                user.Email,
                user.ApiToken,
                user.TokenExpiry
            });
        }

        // GET: api/user/token?email=x&password=y
        [HttpGet("token")]
        public async Task<IActionResult> GetToken([FromQuery] string email, [FromQuery] string password)
        {
            var token = await _authService.GetAccessTokenAsync(email, password);

            if (token == null)
                return Unauthorized(new { message = "Token could not be retrieved." });

            return Ok(new { token });
        }
    }
}

