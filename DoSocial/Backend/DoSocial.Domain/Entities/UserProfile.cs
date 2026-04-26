namespace DoSocial.Domain.Entities;

public class UserProfile : BaseEntity
{
    public string UserId { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Username { get; private set; } = string.Empty;
    public string Bio { get; private set; } = string.Empty;
    public string AvatarUrl { get; private set; } = string.Empty;
    public string CoverUrl { get; private set; } = string.Empty;
    public DateTime? DateOfBirth { get; private set; }
    public string Location { get; private set; } = string.Empty;
    public string Website { get; private set; } = string.Empty;
    public bool IsVerified { get; private set; }
    public bool IsActive { get; private set; }
    public int FollowersCount { get; private set; }
    public int FollowingCount { get; private set; }
    public int PostsCount { get; private set; }

    private readonly List<Post> _posts = new();
    public IReadOnlyCollection<Post> Posts => _posts.AsReadOnly();

    private readonly List<Story> _stories = new();
    public IReadOnlyCollection<Story> Stories => _stories.AsReadOnly();

    private UserProfile() { }

    public UserProfile(string userId, string firstName, string lastName, string username,
        string bio = "", string avatarUrl = "", string coverUrl = "",
        DateTime? dateOfBirth = null, string location = "", string website = "")
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("UserId cannot be empty.", nameof(userId));
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.", nameof(username));

        UserId = userId;
        FirstName = firstName;
        LastName = lastName;
        Username = username;
        Bio = bio;
        AvatarUrl = avatarUrl;
        CoverUrl = coverUrl;
        DateOfBirth = dateOfBirth;
        Location = location;
        Website = website;
        IsVerified = false;
        IsActive = true;
        FollowersCount = 0;
        FollowingCount = 0;
        PostsCount = 0;
    }

    public void UpdateProfile(string firstName, string lastName, string bio,
        string avatarUrl, string coverUrl, string location, string website, DateTime? dateOfBirth)
    {
        FirstName = firstName;
        LastName = lastName;
        Bio = bio;
        AvatarUrl = avatarUrl;
        CoverUrl = coverUrl;
        Location = location;
        Website = website;
        DateOfBirth = dateOfBirth;
        UpdateTimestamp();
    }

    public void IncrementFollowers() { FollowersCount++; UpdateTimestamp(); }
    public void DecrementFollowers() { if (FollowersCount > 0) FollowersCount--; UpdateTimestamp(); }
    public void IncrementFollowing() { FollowingCount++; UpdateTimestamp(); }
    public void DecrementFollowing() { if (FollowingCount > 0) FollowingCount--; UpdateTimestamp(); }
    public void IncrementPosts() { PostsCount++; UpdateTimestamp(); }
    public void DecrementPosts() { if (PostsCount > 0) PostsCount--; UpdateTimestamp(); }
    public void Verify() { IsVerified = true; UpdateTimestamp(); }
    public void Activate() { IsActive = true; UpdateTimestamp(); }
    public void Deactivate() { IsActive = false; UpdateTimestamp(); }
    public string GetFullName() => $"{FirstName} {LastName}";
}
