using DoEvent.Domain.Entities;

namespace DoEvent.Domain.Interfaces;

public interface IEventRepository
{
    Task<Event?> GetByIdAsync(int id);
    Task<IReadOnlyList<Event>> GetAllAsync();
    Task<IReadOnlyList<Event>> GetByCategoryAsync(int categoryId);
    Task<IReadOnlyList<Event>> GetByOrganizerAsync(int organizerId);
    Task<IReadOnlyList<Event>> GetUpcomingEventsAsync();
    Task<IReadOnlyList<Event>> GetByStatusAsync(EventStatus status);
    Task<IReadOnlyList<Event>> SearchAsync(string keyword);
    Task<Event> AddAsync(Event ev);
    Task<Event> UpdateAsync(Event ev);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<int> GetTotalCountAsync();
}

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(int id);
    Task<IReadOnlyList<Ticket>> GetByEventAsync(int eventId);
    Task<Ticket> AddAsync(Ticket ticket);
    Task<Ticket> UpdateAsync(Ticket ticket);
    Task<bool> DeleteAsync(int id);
}

public interface IRegistrationRepository
{
    Task<Registration?> GetByIdAsync(int id);
    Task<IReadOnlyList<Registration>> GetByEventAsync(int eventId);
    Task<IReadOnlyList<Registration>> GetByAttendeeAsync(int attendeeId);
    Task<IReadOnlyList<Registration>> GetByStatusAsync(RegistrationStatus status);
    Task<Registration?> GetByQrCodeAsync(string qrCode);
    Task<Registration> AddAsync(Registration registration);
    Task<Registration> UpdateAsync(Registration registration);
    Task<bool> DeleteAsync(int id);
    Task<int> GetRegistrationCountByEventAsync(int eventId);
    Task<decimal> GetTotalRevenueByEventAsync(int eventId);
}

public interface IAttendeeRepository
{
    Task<Attendee?> GetByIdAsync(int id);
    Task<Attendee?> GetByEmailAsync(string email);
    Task<IReadOnlyList<Attendee>> GetAllAsync();
    Task<Attendee> AddAsync(Attendee attendee);
    Task<Attendee> UpdateAsync(Attendee attendee);
    Task<bool> ExistsByEmailAsync(string email);
}

public interface IOrganizerRepository
{
    Task<Organizer?> GetByIdAsync(int id);
    Task<IReadOnlyList<Organizer>> GetAllAsync();
    Task<Organizer> AddAsync(Organizer organizer);
    Task<Organizer> UpdateAsync(Organizer organizer);
    Task<bool> DeleteAsync(int id);
}

public interface IVenueRepository
{
    Task<Venue?> GetByIdAsync(int id);
    Task<IReadOnlyList<Venue>> GetAllAsync();
    Task<IReadOnlyList<Venue>> SearchAsync(string keyword);
    Task<Venue> AddAsync(Venue venue);
    Task<Venue> UpdateAsync(Venue venue);
    Task<bool> DeleteAsync(int id);
}

public interface ISpeakerRepository
{
    Task<Speaker?> GetByIdAsync(int id);
    Task<IReadOnlyList<Speaker>> GetByEventAsync(int eventId);
    Task<Speaker> AddAsync(Speaker speaker);
    Task<Speaker> UpdateAsync(Speaker speaker);
    Task<bool> DeleteAsync(int id);
}

public interface ISponsorRepository
{
    Task<Sponsor?> GetByIdAsync(int id);
    Task<IReadOnlyList<Sponsor>> GetByEventAsync(int eventId);
    Task<Sponsor> AddAsync(Sponsor sponsor);
    Task<Sponsor> UpdateAsync(Sponsor sponsor);
    Task<bool> DeleteAsync(int id);
}

public interface IEventCategoryRepository
{
    Task<EventCategory?> GetByIdAsync(int id);
    Task<IReadOnlyList<EventCategory>> GetAllAsync();
    Task<EventCategory> AddAsync(EventCategory category);
    Task<EventCategory> UpdateAsync(EventCategory category);
    Task<bool> DeleteAsync(int id);
}
