using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductivityApi.Data;
using ProductivityApi.Models;
using ProductivityApi.Security;

namespace ProductivityApi.Controllers
{
    [ApiController]
    [Route("items")]
    public class ItemsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly AccessService _access;

        public ItemsController(AppDbContext db, AccessService access)
        {
            _db = db;
            _access = access;
        }

        private int CurrentUserId => (int)(HttpContext.Items["UserId"] ?? 0);

        public record CreateItemDto(ItemKind Kind, string Title, string? Content, DateTime? DueAtUtc,
            List<ShareDto>? Shares = null);
        public record UpdateItemDto(string? Title, string? Content, DateTime? DueAtUtc);
        public record ShareDto(string UserName, PermissionRole Role);

        [HttpGet]
        public async Task<IActionResult> GetMyAndShared()
        {
            int uid = CurrentUserId;
            var owned = await _db.Items.Where(i => i.OwnerId == uid).ToListAsync();
            var sharedIds = await _db.ItemShares.Where(s => s.GranteeUserId == uid).Select(s => s.ItemId).ToListAsync();
            var shared = await _db.Items.Where(i => sharedIds.Contains(i.Id)).ToListAsync();
            return Ok(new { owned, shared });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOne(int id)
        {
            var item = await _db.Items.Include(i => i.Shares).FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound();

            if (!await _access.CanReadAsync(CurrentUserId, item)) return StatusCode(403, "Forbidden.");
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateItemDto dto)
        {
            var item = new Item
            {
                Kind = dto.Kind,
                Title = dto.Title,
                Content = dto.Content,
                DueAtUtc = dto.DueAtUtc,
                OwnerId = CurrentUserId
            };
            _db.Items.Add(item);
            await _db.SaveChangesAsync();

            // Optional shares from creation
            if (dto.Shares != null && dto.Shares.Count > 0)
            {
                foreach (var s in dto.Shares)
                {
                    var grantee = await _db.Users.FirstOrDefaultAsync(u => u.UserName == s.UserName);
                    if (grantee == null) continue;
                    _db.ItemShares.Add(new ItemShare
                    {
                        ItemId = item.Id,
                        GranteeUserId = grantee.Id,
                        GrantedByUserId = CurrentUserId,
                        Role = s.Role
                    });
                }
                await _db.SaveChangesAsync();
            }

            return CreatedAtAction(nameof(GetOne), new { id = item.Id }, item);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateItemDto dto)
        {
            var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound();

            if (!await _access.CanWriteAsync(CurrentUserId, item)) return StatusCode(403, "Forbidden.");

            if (!string.IsNullOrWhiteSpace(dto.Title)) item.Title = dto.Title;
            if (dto.Content != null) item.Content = dto.Content;
            if (dto.DueAtUtc.HasValue) item.DueAtUtc = dto.DueAtUtc;
            item.UpdatedAtUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound();

            // Only owner or admin share
            if (!await _access.CanAdminAsync(CurrentUserId, item)) return StatusCode(403, "Forbidden.");

            _db.Items.Remove(item);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // SHARING

        [HttpPost("{id:int}/share")]
        public async Task<IActionResult> Share(int id, [FromBody] ShareDto dto)
        {
            var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound();

            if (!await _access.CanAdminAsync(CurrentUserId, item)) return StatusCode(403, "Forbidden.");

            var grantee = await _db.Users.FirstOrDefaultAsync(u => u.UserName == dto.UserName);
            if (grantee == null) return NotFound("Grantee user not found.");

            var existing = await _db.ItemShares.FirstOrDefaultAsync(s => s.ItemId == id && s.GranteeUserId == grantee.Id);
            if (existing == null)
            {
                _db.ItemShares.Add(new ItemShare
                {
                    ItemId = id,
                    GranteeUserId = grantee.Id,
                    GrantedByUserId = CurrentUserId,
                    Role = dto.Role
                });
            }
            else
            {
                existing.Role = dto.Role;
            }

            await _db.SaveChangesAsync();
            return Ok(new { Message = "Share granted/updated." });
        }

        [HttpDelete("{id:int}/share/{userName}")]
        public async Task<IActionResult> Revoke(int id, string userName)
        {
            var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound();

            if (!await _access.CanAdminAsync(CurrentUserId, item)) return StatusCode(403, "Forbidden.");

            var grantee = await _db.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            if (grantee == null) return NotFound("Grantee user not found.");

            var share = await _db.ItemShares.FirstOrDefaultAsync(s => s.ItemId == id && s.GranteeUserId == grantee.Id);
            if (share == null) return NotFound();

            _db.ItemShares.Remove(share);
            await _db.SaveChangesAsync();
            return Ok(new { Message = "Share revoked." });
        }
    }
}