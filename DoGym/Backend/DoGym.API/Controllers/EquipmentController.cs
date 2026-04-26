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
public class EquipmentController : ControllerBase
{
    private readonly IMediator _mediator;

    public EquipmentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EquipmentDTO>>> GetAll([FromQuery] bool availableOnly = false)
    {
        var query = new GetAllEquipmentQuery { AvailableOnly = availableOnly };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EquipmentDTO>> GetById(int id)
    {
        var result = await _mediator.Send(new GetEquipmentByIdQuery { Id = id });
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("available")]
    public async Task<ActionResult<IReadOnlyList<EquipmentDTO>>> GetAvailable()
    {
        var query = new GetAvailableEquipmentQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("type/{equipmentType}")]
    public async Task<ActionResult<IReadOnlyList<EquipmentDTO>>> GetByType(EquipmentType equipmentType)
    {
        var query = new GetEquipmentByTypeQuery { EquipmentType = equipmentType };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("location/{location}")]
    public async Task<ActionResult<IReadOnlyList<EquipmentDTO>>> GetByLocation(string location)
    {
        var query = new GetEquipmentByLocationQuery { Location = location };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("room/{room}")]
    public async Task<ActionResult<IReadOnlyList<EquipmentDTO>>> GetByRoom(string room)
    {
        var query = new GetEquipmentByRoomQuery { Room = room };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("due-maintenance")]
    public async Task<ActionResult<IReadOnlyList<EquipmentDTO>>> GetDueForMaintenance()
    {
        var query = new GetDueForMaintenanceQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("overdue-maintenance")]
    public async Task<ActionResult<IReadOnlyList<EquipmentDTO>>> GetOverdueForMaintenance()
    {
        var query = new GetOverdueForMaintenanceQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}/usage")]
    public async Task<ActionResult<IReadOnlyList<EquipmentUsageDTO>>> GetUsageHistory(int id, [FromQuery] int days = 30)
    {
        var query = new GetEquipmentUsageQuery { EquipmentId = id, Days = days };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}/maintenance")]
    public async Task<ActionResult<IReadOnlyList<MaintenanceRecordDTO>>> GetMaintenanceHistory(int id)
    {
        var query = new GetEquipmentMaintenanceQuery { EquipmentId = id };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    [RequirePermission("gym.equipment.create")]
    public async Task<ActionResult<EquipmentDTO>> Create([FromBody] CreateEquipmentCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [RequirePermission("gym.equipment.update")]
    public async Task<ActionResult<EquipmentDTO>> Update(int id, [FromBody] UpdateEquipmentCommand command)
    {
        var updateCommand = new UpdateEquipmentCommand
        {
            Id = id,
            Name = command.Name,
            Description = command.Description,
            EquipmentType = command.EquipmentType,
            Brand = command.Brand,
            Model = command.Model,
            Location = command.Location,
            Room = command.Room,
            ImageUrl = command.ImageUrl,
            Specifications = command.Specifications,
            Notes = command.Notes,
            MaintenanceIntervalDays = command.MaintenanceIntervalDays
        };
        var result = await _mediator.Send(updateCommand);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("{id}/set-available")]
    [RequirePermission("gym.equipment.update")]
    public async Task<ActionResult> SetAvailable(int id)
    {
        var result = await _mediator.Send(new SetEquipmentAvailableCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpPost("{id}/set-unavailable")]
    [RequirePermission("gym.equipment.update")]
    public async Task<ActionResult> SetUnavailable(int id, [FromBody] string reason = "")
    {
        var result = await _mediator.Send(new SetEquipmentUnavailableCommand { Id = id, Reason = reason });
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpPost("{id}/schedule-maintenance")]
    [RequirePermission("gym.equipment.update")]
    public async Task<ActionResult> ScheduleMaintenance(int id, [FromBody] ScheduleMaintenanceCommand command)
    {
        var scheduleCommand = new ScheduleMaintenanceCommand
        {
            Id = id,
            MaintenanceDate = command.MaintenanceDate,
            Description = command.Description,
            MaintenanceType = command.MaintenanceType,
            EstimatedCost = command.EstimatedCost,
            PerformedBy = command.PerformedBy,
            Notes = command.Notes
        };
        var result = await _mediator.Send(scheduleCommand);
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpPost("{id}/record-usage")]
    [RequirePermission("gym.equipment.update")]
    public async Task<ActionResult> RecordUsage(int id, [FromBody] RecordUsageCommand command)
    {
        var recordCommand = new RecordUsageCommand
        {
            Id = id,
            UserId = command.UserId,
            UserType = command.UserType,
            UsageType = command.UsageType,
            DurationMinutes = command.DurationMinutes,
            Notes = command.Notes
        };
        var result = await _mediator.Send(recordCommand);
        if (!result) return BadRequest();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [RequirePermission("gym.equipment.delete")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteEquipmentCommand { Id = id });
        if (!result) return BadRequest();
        return NoContent();
    }
}
