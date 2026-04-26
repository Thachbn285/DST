using DoSocial.Domain.Entities;
using DoSocial.Domain.Interfaces;
using DoSocial.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoSocial.Infrastructure.Repositories;

public class EfUserProfileRepository : IUserProfileRepository
{
    private readonly DoSocialDbContext _context;

    public EfUserProfileRepository(DoSocialDbContext context)
    {
        _context = context;
    }

    public async Task<UserProfile?> GetByIdAsync(int id)
    {
        return await _context.UserProfiles
            .Include(u => u.Posts)
            .Include(u => u.Stories)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<UserProfile?> GetByUserIdAsync(string userId)
    {
        return await _context.UserProfiles.FirstOrDefaultAsync(u => u.UserId == userId);
    }

    public async Task<UserProfile?> GetByUsernameAsync(string username)
    {
        return await _context.UserProfiles.FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<IReadOnlyList<UserProfile>> SearchAsync(string searchTerm)
    {
        return await _context.UserProfiles
            .Where(u => u.Username.Contains(searchTerm) || u.FirstName.Contains(searchTerm) || u.LastName.Contains(searchTerm))
            .ToListAsync();
    }

    public async Task<UserProfile> AddAsync(UserProfile profile)
    {
        await _context.UserProfiles.AddAsync(profile);
        await _context.SaveChangesAsync();
        return profile;
    }

    public async Task UpdateAsync(UserProfile profile)
    {
        _context.UserProfiles.Update(profile);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var profile = await _context.UserProfiles.FindAsync(id);
        if (profile != null)
        {
            _context.UserProfiles.Remove(profile);
            await _context.SaveChangesAsync();
        }
    }
}

public class EfPostRepository : IPostRepository
{
    private readonly DoSocialDbContext _context;

    public EfPostRepository(DoSocialDbContext context)
    {
        _context = context;
    }

    public async Task<Post?> GetByIdAsync(int id)
    {
        return await _context.Posts.Include(p => p.UserProfile).FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IReadOnlyList<Post>> GetByUserAsync(int userProfileId)
    {
        return await _context.Posts
            .Where(p => p.UserProfileId == userProfileId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Post>> GetFeedAsync(int userProfileId)
    {
        var followingIds = await _context.Follows
            .Where(f => f.FollowerId == userProfileId)
            .Select(f => f.FollowingId)
            .ToListAsync();

        followingIds.Add(userProfileId);

        return await _context.Posts
            .Where(p => followingIds.Contains(p.UserProfileId))
            .Include(p => p.UserProfile)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Post> AddAsync(Post post)
    {
        await _context.Posts.AddAsync(post);
        await _context.SaveChangesAsync();
        return post;
    }

    public async Task UpdateAsync(Post post)
    {
        _context.Posts.Update(post);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post != null)
        {
            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
        }
    }
}
