namespace DoEcommerce.Domain.Events;

public abstract class DomainEvent
{
    public DateTime OccurredOn { get; protected set; }
    public Guid Id { get; protected set; }

    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        OccurredOn = DateTime.UtcNow;
    }
}
