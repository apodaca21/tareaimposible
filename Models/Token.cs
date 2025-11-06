using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductivityApi.Models
{
    public class Token
    {
        public int Id { get; set; }

        [Required, MaxLength(512)]
        public string Value { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAtUtc { get; set; }
        public bool IsRevoked { get; set; } = false;

        // Relationships
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}