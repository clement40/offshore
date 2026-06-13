using Microsoft.EntityFrameworkCore;
using Offshore.Api.Models;

namespace Offshore.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Spot> Spots => Set<Spot>();
    public DbSet<UserSpot> UserSpots => Set<UserSpot>();
    public DbSet<Conditions> Conditions => Set<Conditions>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<ScoreAdjustment> ScoreAdjustments => Set<ScoreAdjustment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.ClerkId).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();
            entity.OwnsOne(u => u.NotificationPreferences, prefs =>
            {
                prefs.ToJson();
            });
        });

        modelBuilder.Entity<UserSpot>(entity =>
        {
            entity.HasIndex(us => new { us.UserId, us.SpotId }).IsUnique();
        });

        // Un seul cache de conditions par spot
        modelBuilder.Entity<Conditions>(entity =>
        {
            entity.HasIndex(c => c.SpotId).IsUnique();
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasIndex(s => new { s.UserId, s.SessionDate });
            entity.OwnsOne(s => s.ConditionsSnapshot, snap => snap.ToJson());
        });

        modelBuilder.Entity<ScoreAdjustment>(entity =>
        {
            entity.HasIndex(a => a.SpotId);
            entity.OwnsOne(a => a.ConditionsPattern, pat => pat.ToJson());
        });
    }
}
