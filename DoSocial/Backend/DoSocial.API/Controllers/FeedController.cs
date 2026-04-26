using DoSocial.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DoSocial.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FeedController : ControllerBase
{
    private readonly IMediator _mediator;

    public FeedController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{userProfileId}")]
    public async Task<IActionResult> GetFeed(int userProfileId)
    {
        var query = new GetUserFeedQuery(userProfileId);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
