using System.ComponentModel.DataAnnotations;

namespace ProductivityApi.Models
{
    public class ItemShare
    {
        public int Id { get; set; }

        // The item being shared
        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        // Who receives the permission
        public int GranteeUserId { get; set; }
        public User GranteeUser { get; set; } = null!;

        // Who granted the permission (usually owner or admin)
        public int GrantedByUserId { get; set; }
        public User GrantedByUser { get; set; } = null!;

        public PermissionRole Role { get; set; } = PermissionRole.Admin;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}