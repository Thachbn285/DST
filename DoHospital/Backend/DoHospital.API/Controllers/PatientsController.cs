using DoHospital.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DoHospital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PatientsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllPatientsQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
