using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductivityApi.Data;
using ProductivityApi.Models;
using ProductivityApi.Security;

namespace ProductivityApi.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly TokenService _tokenService;

        public AuthController(AppDbContext db, TokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        public record RegisterDto(string UserName, string Password);
        public record LoginDto(string UserName, string Password);
        public record TokenResponse(string Token, DateTime ExpiresAtUtc);

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            dto = dto with { UserName = dto.UserName.Trim() };
            if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("UserName and Password are required.");

            bool exists = await _db.Users.AnyAsync(u => u.UserName == dto.UserName);
            if (exists) return Conflict("Username already exists.");

            var (hash, salt) = PasswordHasher.HashPassword(dto.Password);
            var user = new User { UserName = dto.UserName, PasswordHash = hash, PasswordSalt = salt };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var (token, expires, _) = _tokenService.IssueToken(user.Id, 60);
            return Ok(new TokenResponse(token, expires));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == dto.UserName);
            if (user == null || !PasswordHasher.Verify(dto.Password, user.PasswordHash, user.PasswordSalt))
                return Unauthorized("Invalid credentials.");

            var (token, expires, _) = _tokenService.IssueToken(user.Id, 60);
            return Ok(new TokenResponse(token, expires));
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            string? auth = Request.Headers.Authorization;
            if (string.IsNullOrWhiteSpace(auth) || !auth.StartsWith("Bearer "))
                return BadRequest("Missing Authorization: Bearer <token>");

            string token = auth.Substring("Bearer ".Length).Trim();
            _tokenService.RevokeToken(token);
            return Ok(new { Message = "Logged out." });
        }
    }
}