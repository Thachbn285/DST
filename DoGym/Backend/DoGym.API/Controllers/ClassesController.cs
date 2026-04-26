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
public class ClassesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClassesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GymClassDTO>>> GetAll([FromQuery] bool activeOnly = false)
    {
        var query = new GetAllClassesQuery { ActiveOnly = activeOnly };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GymClassDTO>> GetById(int id)
    {
        var result = await _mediator.Send(new GetClassByIdQuery { Id = id });
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("upcoming")]
    public async Task<ActionResult<IReadOnlyList<GymClassDTO>>> GetUpcoming()
    {
        var query = new GetUpcomingClassesQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("today")]
    public async Task<ActionResult<IReadOnlyList<GymClassDTO>>> GetToday()
    {
        var query = new GetTodayClassesQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("this-week")]
    public async Task<ActionResult<IReadOnlyList<GymClassDTO>>> GetThisWeek()
    {
        var query = new GetThisWeekClassesQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("available")]
    public async Task<ActionResult<IReadOnlyList<GymClassDTO>>> GetAvailable()
    {
        var query = new GetAvailableClassesQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("type/{classType}")]
    public async Task<ActionResult<IReadOnlyList<GymClassDTO>>> GetByType(ClassType classType)
    {
        var query = new GetClassesByTypeQuery { ClassType = classType };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("trainer/{trainerId}")]
    public async Task<ActionResult<IReadOnlyList<GymClassDTO>>> GetByTrainer(int trainerId)
    {
        var query = new GetClassesByTrainerQuery { TrainerId = trainerId };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}/bookings")]
    public async Task<ActionResult<IReadOnlyList<ClassBookingDTO>>> GetBookings(int id)
    {
        var query = new GetClassBookingsQuery { ClassId = id };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    [RequirePermission("gym.classes.create")]
    public async Task<ActionResult<GymClassDTO>> Create([FromBody] CreateGymClassCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [RequirePermission("gym.classes.update")]
    public async Task<ActionResult<GymClassDTO>> Update(int id, [FromBody] UpdateGymClassCommand command)
    {
        var updateCommand = new UpdateGymClassCommand
        {
            Id = id,
            Name = command.Name,
            Description = command.Description,
            ClassType = command.ClassType,
            MaxCapacity = command.MaxCapacity,
            StartTime = command.StartTime,
            EndTime = command.EndTime,
            DayOfWeek = command.DayOfWeek,
            IsRecurring = command.IsRecurring,
            Price = command.Price,
            Room = command.Room,
            Equipment = command.Equipment,
            Requirements = command.Requirements,
            ImageUrl = command.ImageUrl,
            TrainerId = command.TrainerId
        };
        var result = await _mediator.Send(updateCommand);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("{id}/activate")]
    [RequirePermission("gym.classes.update")]
    public async Task<ActionResult> Activate(int id)
    {
        var result = await _mediator.Send(new ActivateClassCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpPost("{id}/deactivate")]
    [RequirePermission("gym.classes.update")]
    public async Task<ActionResult> Deactivate(int id)
    {
        var result = await _mediator.Send(new DeactivateClassCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpPut("{id}/capacity")]
    [RequirePermission("gym.classes.update")]
    public async Task<ActionResult> UpdateCapacity(int id, [FromBody] UpdateCapacityCommand command)
    {
        var updateCommand = new UpdateCapacityCommand
        {
            Id = id,
            MaxCapacity = command.MaxCapacity
        };
        var result = await _mediator.Send(updateCommand);
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpPut("{id}/price")]
    [RequirePermission("gym.classes.update")]
    public async Task<ActionResult> UpdatePrice(int id, [FromBody] UpdatePriceCommand command)
    {
        var updateCommand = new UpdatePriceCommand
        {
            Id = id,
            Price = command.Price
        };
        var result = await _mediator.Send(updateCommand);
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [RequirePermission("gym.classes.delete")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteClassCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }
}
