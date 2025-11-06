using System.Security.Cryptography;
using ProductivityApi.Data;
using ProductivityApi.Models;

namespace ProductivityApi.Security
{
    public class TokenService
    {
        private readonly AppDbContext _db;
        public TokenService(AppDbContext db) => _db = db;

        public (string tokenValue, DateTime expiresUtc, Token tokenEntity) IssueToken(int userId, int minutesValid = 60)
        {
            // 256-bit token (32 bytes) -> base64-url
            byte[] bytes = RandomNumberGenerator.GetBytes(32);
            string token = Convert.ToBase64String(bytes)
                .Replace('+', '-').Replace('/', '_').TrimEnd('=');

            var entity = new Token
            {
                UserId = userId,
                Value = token,
                CreatedAtUtc = DateTime.UtcNow,
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(minutesValid),
                IsRevoked = false
            };
            _db.Tokens.Add(entity);
            _db.SaveChanges();
            return (token, entity.ExpiresAtUtc, entity);
        }

        public void RevokeToken(string tokenValue)
        {
            var token = _db.Tokens.FirstOrDefault(t => t.Value == tokenValue);
            if (token != null)
            {
                token.IsRevoked = true;
                _db.SaveChanges();
            }
        }
    }
}