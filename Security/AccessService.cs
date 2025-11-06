using Microsoft.EntityFrameworkCore;
using ProductivityApi.Data;
using ProductivityApi.Models;

namespace ProductivityApi.Security
{
    public class AccessService
    {
        private readonly AppDbContext _db;
        public AccessService(AppDbContext db) => _db = db;

        public async Task<bool> CanReadAsync(int userId, Item item)
        {
            if (item.OwnerId == userId) return true;
            return await _db.ItemShares.AnyAsync(s => s.ItemId == item.Id && s.GranteeUserId == userId);
        }

        public async Task<bool> CanWriteAsync(int userId, Item item)
        {
            if (item.OwnerId == userId) return true;
            var share = await _db.ItemShares.FirstOrDefaultAsync(s => s.ItemId == item.Id && s.GranteeUserId == userId);
            return share != null && (share.Role == PermissionRole.Write || share.Role == PermissionRole.Admin);
        }

        public async Task<bool> CanAdminAsync(int userId, Item item)
        {
            if (item.OwnerId == userId) return true;
            var share = await _db.ItemShares.FirstOrDefaultAsync(s => s.ItemId == item.Id && s.GranteeUserId == userId);
            return share != null && share.Role == PermissionRole.Admin;
        }
    }
}