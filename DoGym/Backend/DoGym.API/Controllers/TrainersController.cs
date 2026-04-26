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
public class TrainersController : ControllerBase
{
    private readonly IMediator _mediator;

    public TrainersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TrainerDTO>>> GetAll([FromQuery] bool activeOnly = false)
    {
        var query = new GetAllTrainersQuery { ActiveOnly = activeOnly };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TrainerDTO>> GetById(int id)
    {
        var result = await _mediator.Send(new GetTrainerByIdQuery { Id = id });
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("{id}/classes")]
    public async Task<ActionResult<IReadOnlyList<GymClassDTO>>> GetClasses(int id)
    {
        var query = new GetTrainerClassesQuery { TrainerId = id };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}/sessions")]
    public async Task<ActionResult<IReadOnlyList<PersonalTrainingSessionDTO>>> GetSessions(int id)
    {
        var query = new GetTrainerSessionsQuery { TrainerId = id };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}/ratings")]
    public async Task<ActionResult<IReadOnlyList<TrainerRatingDTO>>> GetRatings(int id)
    {
        var query = new GetTrainerRatingsQuery { TrainerId = id };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("available")]
    public async Task<ActionResult<IReadOnlyList<TrainerDTO>>> GetAvailable()
    {
        var query = new GetAvailableTrainersQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("specialization/{specialization}")]
    public async Task<ActionResult<IReadOnlyList<TrainerDTO>>> GetBySpecialization(string specialization)
    {
        var query = new GetTrainersBySpecializationQuery { Specialization = specialization };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("top-rated")]
    public async Task<ActionResult<IReadOnlyList<TrainerDTO>>> GetTopRated([FromQuery] int count = 10)
    {
        var query = new GetTopRatedTrainersQuery { Count = count };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("available-timeslot")]
    public async Task<ActionResult<IReadOnlyList<TrainerDTO>>> GetAvailableForTimeSlot(
        [FromQuery] DateTime startTime, [FromQuery] DateTime endTime)
    {
        var query = new GetTrainersAvailableForTimeSlotQuery { StartTime = startTime, EndTime = endTime };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    [RequirePermission("gym.trainers.create")]
    public async Task<ActionResult<TrainerDTO>> Create([FromBody] CreateTrainerCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [RequirePermission("gym.trainers.update")]
    public async Task<ActionResult<TrainerDTO>> Update(int id, [FromBody] UpdateTrainerCommand command)
    {
        var updateCommand = new UpdateTrainerCommand
        {
            Id = id,
            FirstName = command.FirstName,
            LastName = command.LastName,
            PhoneNumber = command.PhoneNumber,
            Specialization = command.Specialization,
            Bio = command.Bio,
            HourlyRate = command.HourlyRate,
            Certifications = command.Certifications,
            YearsOfExperience = command.YearsOfExperience,
            Education = command.Education,
            Languages = command.Languages,
            ProfilePicture = command.ProfilePicture
        };
        var result = await _mediator.Send(updateCommand);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("{id}/activate")]
    [RequirePermission("gym.trainers.update")]
    public async Task<ActionResult> Activate(int id)
    {
        var result = await _mediator.Send(new ActivateTrainerCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpPost("{id}/deactivate")]
    [RequirePermission("gym.trainers.update")]
    public async Task<ActionResult> Deactivate(int id)
    {
        var result = await _mediator.Send(new DeactivateTrainerCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpGet("{id}/availability")]
    public async Task<ActionResult<bool> CheckAvailability(int id, [FromQuery] DateTime startTime, [FromQuery] DateTime endTime)
    {
        var query = new CheckTrainerAvailabilityQuery { TrainerId = id, StartTime = startTime, EndTime = endTime };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [RequirePermission("gym.trainers.delete")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteTrainerCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }
}
