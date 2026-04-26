using DoEvent.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DoEvent.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EventsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllEventsQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
