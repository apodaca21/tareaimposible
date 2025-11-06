using Microsoft.EntityFrameworkCore;
using ProductivityApi.Models;

namespace ProductivityApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Token> Tokens => Set<Token>();
        public DbSet<Item> Items => Set<Item>();
        public DbSet<ItemShare> ItemShares => Set<ItemShare>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique();

            modelBuilder.Entity<Item>()
                .HasOne(i => i.Owner)
                .WithMany(u => u.Items)
                .HasForeignKey(i => i.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ItemShare>()
                .HasOne(s => s.Item)
                .WithMany(i => i.Shares)
                .HasForeignKey(s => s.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ItemShare>()
                .HasOne(s => s.GranteeUser)
                .WithMany(u => u.SharesReceived)
                .HasForeignKey(s => s.GranteeUserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ItemShare>()
                .HasOne(s => s.GrantedByUser)
                .WithMany(u => u.SharesGiven)
                .HasForeignKey(s => s.GrantedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Token>()
                .HasOne(t => t.User)
                .WithMany(u => u.Tokens)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}