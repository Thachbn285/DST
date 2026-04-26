using DoSocial.Application.DTOs;
using DoSocial.Domain.Interfaces;
using MediatR;

namespace DoSocial.Application.Queries;

public record GetUserFeedQuery(int UserProfileId) : IRequest<IEnumerable<PostDto>>;

public class GetUserFeedHandler : IRequestHandler<GetUserFeedQuery, IEnumerable<PostDto>>
{
    private readonly IPostRepository _postRepository;

    public GetUserFeedHandler(IPostRepository postRepository)
    {
        _postRepository = postRepository;
    }

    public async Task<IEnumerable<PostDto>> Handle(GetUserFeedQuery request, CancellationToken cancellationToken)
    {
        var posts = await _postRepository.GetFeedAsync(request.UserProfileId);
        return posts.Select(p => new PostDto
        {
            Id = p.Id,
            Content = p.Content,
            ImageUrl = p.ImageUrl,
            LikeCount = p.LikeCount,
            CommentCount = p.CommentCount,
            AuthorName = p.UserProfile.Username,
            AuthorAvatar = p.UserProfile.AvatarUrl,
            CreatedAt = p.CreatedAt
        });
    }
}
