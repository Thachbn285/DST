namespace DoSocial.Domain.Entities;

public class Post : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int LikeCount { get; set; }
    public int CommentCount { get; set; }
    public int UserProfileId { get; set; }
    public virtual UserProfile UserProfile { get; set; } = null!;
}

public class Comment : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public int PostId { get; set; }
    public virtual Post Post { get; set; } = null!;
    public int UserProfileId { get; set; }
    public virtual UserProfile UserProfile { get; set; } = null!;
}

public class Story : BaseEntity
{
    public string MediaUrl { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public int UserProfileId { get; set; }
    public virtual UserProfile UserProfile { get; set; } = null!;
}

public class Follow : BaseEntity
{
    public int FollowerId { get; set; }
    public virtual UserProfile Follower { get; set; } = null!;
    public int FollowingId { get; set; }
    public virtual UserProfile Following { get; set; } = null!;
}
