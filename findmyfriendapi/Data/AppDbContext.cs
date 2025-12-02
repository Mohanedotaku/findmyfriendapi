using Microsoft.EntityFrameworkCore;
using findmyfriendapi.Models;

namespace findmyfriendapi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<LocationRequest> LocationRequests { get; set; }
    public DbSet<LocationResponse> LocationResponses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasMany(u => u.LocationRequests)
                .WithOne(lr => lr.User)
                .HasForeignKey(lr => lr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(u => u.LocationResponses)
                .WithOne(lr => lr.User)
                .HasForeignKey(lr => lr.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure LocationRequest entity
        modelBuilder.Entity<LocationRequest>(entity =>
        {
            entity.HasIndex(lr => new { lr.UserId, lr.PhoneNumber, lr.Timestamp });
        });

        // Configure LocationResponse entity
        modelBuilder.Entity<LocationResponse>(entity =>
        {
            entity.HasIndex(lr => new { lr.UserId, lr.PhoneNumber, lr.Timestamp });
        });
    }
}
