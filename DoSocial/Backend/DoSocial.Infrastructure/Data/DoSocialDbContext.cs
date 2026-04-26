using DoSocial.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DoSocial.Infrastructure.Data;

public class DoSocialDbContext : DbContext
{
    public DoSocialDbContext(DbContextOptions<DoSocialDbContext> options) : base(options)
    {
    }

    public DbSet<UserProfile> UserProfiles { get; set; } = null!;
    public DbSet<Post> Posts { get; set; } = null!;
    public DbSet<Comment> Comments { get; set; } = null!;
    public DbSet<Story> Stories { get; set; } = null!;
    public DbSet<Follow> Follows { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.UserId).IsUnique();
            entity.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.HasOne(p => p.UserProfile).WithMany(u => u.Posts).HasForeignKey(p => p.UserProfileId);
        });

        modelBuilder.Entity<Follow>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.HasOne(f => f.Follower).WithMany().HasForeignKey(f => f.FollowerId).OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(f => f.Following).WithMany().HasForeignKey(f => f.FollowingId).OnDelete(DeleteBehavior.NoAction);
        });
    }
}
