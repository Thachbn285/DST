using DoSocial.Domain.Entities;

namespace DoSocial.Domain.Interfaces;

public interface IUserProfileRepository
{
    Task<UserProfile?> GetByIdAsync(int id);
    Task<UserProfile?> GetByUserIdAsync(string userId);
    Task<UserProfile?> GetByUsernameAsync(string username);
    Task<IReadOnlyList<UserProfile>> SearchAsync(string searchTerm);
    Task<UserProfile> AddAsync(UserProfile profile);
    Task UpdateAsync(UserProfile profile);
    Task DeleteAsync(int id);
}

public interface IPostRepository
{
    Task<Post?> GetByIdAsync(int id);
    Task<IReadOnlyList<Post>> GetByUserAsync(int userProfileId);
    Task<IReadOnlyList<Post>> GetFeedAsync(int userProfileId);
    Task<Post> AddAsync(Post post);
    Task UpdateAsync(Post post);
    Task DeleteAsync(int id);
}
