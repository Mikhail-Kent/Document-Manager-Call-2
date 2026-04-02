using DocumentManagerApi.Data;
using DocumentManagerApi.Dtos.Auth;
using DocumentManagerApi.Models;
using DocumentManagerApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagerApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly PasswordService _passwordService;
        private readonly TokenService _tokenService;

        public AuthController(AppDbContext db, PasswordService passwordService, TokenService tokenService)
        {
            _db = db;
            _passwordService = passwordService;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || request.Username.Length > 100)
            {
                return BadRequest("Invalid username");
            }

            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            {
                return BadRequest("Invalid password");
            }

            var exists = await _db.Users.AnyAsync(x => x.Username == request.Username);
            if (exists)
            {
                return BadRequest("Username already exists");
            }

            var user = new AppUser
            {
                Id = Guid.NewGuid().ToString(),
                Username = request.Username.Trim(),
                PasswordHash = _passwordService.HashPassword(request.Password),
                Role = "User",
                CreatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Created(string.Empty, new
            {
                username = user.Username,
                role = user.Role
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Username == request.Username);
            if (user is null)
            {
                return Unauthorized("Invalid username or password");
            }

            var valid = _passwordService.VerifyPassword(request.Password, user.PasswordHash);
            if (!valid)
            {
                return Unauthorized("Invalid username or password");
            }

            var token = _tokenService.GenerateToken(user);

            return Ok(new AuthResponse
            {
                Token = token,
                Role = user.Role,
                ExpiresIn = 3600
            });
        }
    }
}
