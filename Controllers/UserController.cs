using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskFlowWebApi.Dtos;
using TaskFlowWebApi.Helpers;
using TaskFlowWebApi.Services;

namespace TaskFlowWebApi.Controllers
{
    [ApiController]
    [Route("auth")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly IConfiguration _config;

        public UserController(IUserService service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            var success = await _service.Register(dto);

            if (!success)
                return BadRequest("Username already exists.");

            return Ok("User registered.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            var user = await _service.ValidateUser(dto);

            if (user == null)
                return Unauthorized("Invalid username/password.");

            var token = JwtTokenGenerator.GenerateToken(user, _config["Jwt:Key"]);

            return Ok(new { Token = token });
        }
    }
}
