using Microsoft.AspNetCore.Mvc;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System.Threading.Tasks;

namespace SugarCreamly.Orders.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersApiController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersApiController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // POST: api/usersapi/register
        [HttpPost("register")]
        public async Task<ActionResult<UserAccount>> Register([FromBody] RegisterRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest("Invalid registration request.");
            }

            var existing = await _userRepository.GetByEmailAsync(request.Email);
            if (existing != null)
            {
                return Conflict("El correo electrónico ya está registrado.");
            }

            var user = new UserAccount
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = request.Password, // Texto plano para demostración académica
                Role = request.Role
            };

            await _userRepository.CreateAsync(user);
            return Ok(user);
        }

        // POST: api/usersapi/login
        [HttpPost("login")]
        public async Task<ActionResult<UserAccount>> Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest("Invalid login request.");
            }

            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null || user.PasswordHash != request.Password)
            {
                return Unauthorized("Credenciales incorrectas.");
            }

            return Ok(user);
        }
    }

    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Cliente";
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
