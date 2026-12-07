using API1.Auth;
using API1.DTOs;
using API1.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace API1.Controllers
{
    [ApiVersionNeutral]
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthService _auth;
        private readonly IUserService _users;

        public AuthController(IAuthService auth, IUserService users)
        {
            _auth = auth;
            _users = users;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            var result = await _auth.RegisterAsync(dto);
            if (!result.IsSuccess) return Failure(result);
            return CreatedAtAction(nameof(Me), null, result.Value);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting(Policies.LoginRateLimit)]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var result = await _auth.LoginAsync(dto);
            return result.IsSuccess ? Ok(result.Value) : Failure(result);
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var user = await _users.GetByIdAsync(User.GetUserId()!.Value);
            return user is null ? NotFound() : Ok(user);
        }
    }
}
