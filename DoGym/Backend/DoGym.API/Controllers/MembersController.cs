using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DoGym.Application.Commands;
using DoGym.Application.Queries;
using DoGym.Application.DTOs;
using MediatR;
using Shared.Auth.Middleware;

namespace DoGym.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MembersController : ControllerBase
{
    private readonly IMediator _mediator;

    public MembersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MemberDTO>>> GetAll([FromQuery] GetAllMembersQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MemberDTO>> GetById(int id)
    {
        var result = await _mediator.Send(new GetMemberByIdQuery { Id = id });
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("{id}/profile")]
    public async Task<ActionResult<MemberDTO>> GetProfile(int id)
    {
        var result = await _mediator.Send(new GetMemberProfileQuery { Id = id });
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("{id}/bookings")]
    public async Task<ActionResult<IReadOnlyList<ClassBookingDTO>>> GetBookings(int id)
    {
        var result = await _mediator.Send(new GetMemberBookingsQuery { MemberId = id });
        return Ok(result);
    }

    [HttpGet("{id}/sessions")]
    public async Task<ActionResult<IReadOnlyList<PersonalTrainingSessionDTO>>> GetSessions(int id)
    {
        var result = await _mediator.Send(new GetMemberSessionsQuery { MemberId = id });
        return Ok(result);
    }

    [HttpGet("{id}/workout-logs")]
    public async Task<ActionResult<IReadOnlyList<WorkoutLogDTO>>> GetWorkoutLogs(int id)
    {
        var result = await _mediator.Send(new GetMemberWorkoutLogsQuery { MemberId = id });
        return Ok(result);
    }

    [HttpPost]
    [RequirePermission("gym.members.create")]
    public async Task<ActionResult<MemberDTO>> Create([FromBody] CreateMemberCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [RequirePermission("gym.members.update")]
    public async Task<ActionResult<MemberDTO>> Update(int id, [FromBody] UpdateMemberCommand command)
    {
        var updateCommand = new UpdateMemberCommand
        {
            Id = id,
            FirstName = command.FirstName,
            LastName = command.LastName,
            PhoneNumber = command.PhoneNumber,
            Address = command.Address,
            EmergencyContactName = command.EmergencyContactName,
            EmergencyContactPhone = command.EmergencyContactPhone,
            MedicalConditions = command.MedicalConditions,
            FitnessGoals = command.FitnessGoals,
            ProfilePicture = command.ProfilePicture
        };
        var result = await _mediator.Send(updateCommand);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPut("{id}/membership")]
    [RequirePermission("gym.members.update")]
    public async Task<ActionResult> UpdateMembership(int id, [FromBody] UpdateMembershipCommand command)
    {
        var updateMembershipCommand = new UpdateMembershipCommand
        {
            Id = id,
            MembershipType = command.MembershipType,
            StartDate = command.StartDate,
            EndDate = command.EndDate
        };
        var result = await _mediator.Send(updateMembershipCommand);
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpPost("{id}/activate")]
    [RequirePermission("gym.members.update")]
    public async Task<ActionResult> Activate(int id)
    {
        var result = await _mediator.Send(new ActivateMemberCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpPost("{id}/deactivate")]
    [RequirePermission("gym.members.update")]
    public async Task<ActionResult> Deactivate(int id)
    {
        var result = await _mediator.Send(new DeactivateMemberCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpPost("{id}/visit")]
    [RequirePermission("gym.members.update")]
    public async Task<ActionResult> UpdateLastVisit(int id)
    {
        var result = await _mediator.Send(new UpdateLastVisitCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [RequirePermission("gym.members.delete")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteMemberCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }
}
