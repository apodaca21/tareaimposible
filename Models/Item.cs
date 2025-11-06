using System.ComponentModel.DataAnnotations;

namespace ProductivityApi.Models
{
    public class Item
    {
        public int Id { get; set; }

        public ItemKind Kind { get; set; } = ItemKind.Note;

        [Required, MaxLength(140)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(4000)]
        public string? Content { get; set; }

        public DateTime? DueAtUtc { get; set; }

        // Ownership
        public int OwnerId { get; set; }
        public User Owner { get; set; } = null!;

        public ICollection<ItemShare> Shares { get; set; } = new List<ItemShare>();

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}