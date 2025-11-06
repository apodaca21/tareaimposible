using System.ComponentModel.DataAnnotations;

namespace ProductivityApi.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public byte[] PasswordHash { get; set; } = Array.Empty<byte>();

        [Required]
        public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();

        public ICollection<Token> Tokens { get; set; } = new List<Token>();
        public ICollection<Item> Items { get; set; } = new List<Item>();
        public ICollection<ItemShare> SharesGiven { get; set; } = new List<ItemShare>();
        public ICollection<ItemShare> SharesReceived { get; set; } = new List<ItemShare>();
    }
}