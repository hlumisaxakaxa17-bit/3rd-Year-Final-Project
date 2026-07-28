using Microsoft.AspNetCore.Http;
using FoodRescue.API.DTOs;
using FoodRescue.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodRescue.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var success = await _authService.Register(dto);

            if (!success)
                return BadRequest("Email already exists.");

            return Ok("User registered successfully.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _authService.Login(dto);

            if (token == null)
                return Unauthorized("Invalid email or password.");

            return Ok(new
            {
                token = token
            });
        }
    }
}
