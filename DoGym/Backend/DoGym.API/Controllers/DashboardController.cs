using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DoGym.Application.Queries;
using DoGym.Application.DTOs;
using MediatR;
using Shared.Auth.Middleware;

namespace DoGym.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IMediator _mediator;

    public DashboardController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("stats")]
    [RequirePermission("gym.dashboard.read")]
    public async Task<ActionResult<GymStatsDTO>> GetGymStats(
        [FromQuery] DateTime? startDate = null, 
        [FromQuery] DateTime? endDate = null)
    {
        var query = new GetGymStatsQuery 
        { 
            StartDate = startDate ?? DateTime.UtcNow.AddDays(-30),
            EndDate = endDate ?? DateTime.UtcNow
        };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("member-stats")]
    [RequirePermission("gym.members.read")]
    public async Task<ActionResult<MemberStatsDTO>> GetMemberStats()
    {
        var query = new GetMemberStatsQuery { MemberId = 0 }; // Get overall stats
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("recent-activity")]
    [RequirePermission("gym.dashboard.read")]
    public async Task<ActionResult<RecentActivityDTO>> GetRecentActivity([FromQuery] int count = 10)
    {
        var query = new GetRecentActivityQuery { Count = count };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("upcoming-classes")]
    [RequirePermission("gym.classes.read")]
    public async Task<ActionResult<IReadOnlyList<GymClassDTO>>> GetUpcomingClasses([FromQuery] int count = 5)
    {
        var query = new GetUpcomingClassesQuery { Count = count };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("expiring-memberships")]
    [RequirePermission("gym.members.read")]
    public async Task<ActionResult<IReadOnlyList<MemberDTO>>> GetExpiringMemberships([FromQuery] int days = 30)
    {
        var query = new GetMembersExpiringSoonQuery { Days = days };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("equipment-needing-maintenance")]
    [RequirePermission("gym.equipment.read")]
    public async Task<ActionResult<IReadOnlyList<EquipmentDTO>>> GetEquipmentNeedingMaintenance()
    {
        var query = new GetEquipmentNeedingMaintenanceQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("revenue-summary")]
    [RequirePermission("gym.dashboard.read")]
    public async Task<ActionResult<RevenueSummaryDTO>> GetRevenueSummary(
        [FromQuery] DateTime? startDate = null, 
        [FromQuery] DateTime? endDate = null)
    {
        var query = new GetRevenueSummaryQuery 
        { 
            StartDate = startDate ?? DateTime.UtcNow.AddDays(-30),
            EndDate = endDate ?? DateTime.UtcNow
        };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("trainer-performance")]
    [RequirePermission("gym.trainers.read")]
    public async Task<ActionResult<IReadOnlyList<TrainerPerformanceDTO>>> GetTrainerPerformance([FromQuery] int count = 10)
    {
        var query = new GetTrainerPerformanceQuery { Count = count };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("class-attendance")]
    [RequirePermission("gym.classes.read")]
    public async Task<ActionResult<IReadOnlyList<ClassAttendanceDTO>>> GetClassAttendance([FromQuery] int days = 30)
    {
        var query = new GetClassAttendanceQuery { Days = days };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("equipment-usage")]
    [RequirePermission("gym.equipment.read")]
    public async Task<ActionResult<IReadOnlyList<EquipmentUsageDTO>>> GetEquipmentUsage([FromQuery] int days = 30)
    {
        var query = new GetEquipmentUsageSummaryQuery { Days = days };
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}

// Additional DTOs for Dashboard
public class RecentActivityDTO
{
    public List<RecentActivityItemDTO> Activities { get; set; } = new();
}

public class RecentActivityItemDTO
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}

public class RevenueSummaryDTO
{
    public decimal TotalRevenue { get; set; }
    public decimal MembershipRevenue { get; set; }
    public decimal ClassRevenue { get; set; }
    public decimal PersonalTrainingRevenue { get; set; }
    public int TotalMemberships { get; set; }
    public int TotalClasses { get; set; }
    public int TotalSessions { get; set; }
    public Dictionary<DateTime, decimal> DailyRevenue { get; set; } = new();
}

public class TrainerPerformanceDTO
{
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public int TotalClasses { get; set; }
    public int TotalSessions { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageRating { get; set; }
    public int TotalRatings { get; set; }
    public decimal AverageClassSize { get; set; }
}

public class ClassAttendanceDTO
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public DateTime ClassDate { get; set; }
    public int MaxCapacity { get; set; }
    public int BookedCount { get; set; }
    public int AttendedCount { get; set; }
    public decimal AttendanceRate { get; set; }
    public string TrainerName { get; set; } = string.Empty;
}
