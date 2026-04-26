using DoEvent.Application.DTOs;
using DoEvent.Domain.Interfaces;
using MediatR;

namespace DoEvent.Application.Queries;

public record GetAllEventsQuery : IRequest<IEnumerable<EventDto>>;

public class GetAllEventsHandler : IRequestHandler<GetAllEventsQuery, IEnumerable<EventDto>>
{
    private readonly IEventRepository _eventRepository;

    public GetAllEventsHandler(IEventRepository eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public async Task<IEnumerable<EventDto>> Handle(GetAllEventsQuery request, CancellationToken cancellationToken)
    {
        var events = await _eventRepository.GetAllAsync();
        return events.Select(e => new EventDto
        {
            Id = e.Id,
            Name = e.Name,
            Description = e.Description,
            ShortDescription = e.ShortDescription,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            MaxAttendees = e.MaxAttendees,
            CurrentAttendees = e.CurrentAttendees,
            Status = e.Status.ToString(),
            CategoryName = e.Category?.Name ?? string.Empty,
            VenueName = e.Venue?.Name ?? string.Empty,
            OrganizerName = e.Organizer?.Name ?? string.Empty
        });
    }
}
