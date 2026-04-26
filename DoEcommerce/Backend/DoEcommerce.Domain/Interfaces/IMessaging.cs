using DoEcommerce.Domain.Events;

namespace DoEcommerce.Domain.Interfaces;

public interface IRabbitMqPublisher
{
    Task PublishAsync<T>(T @event, string exchange, string routingKey) where T : DomainEvent;
    Task PublishProductEventAsync<T>(T @event) where T : DomainEvent;
    Task PublishOrderEventAsync<T>(T @event) where T : DomainEvent;
    Task PublishCartEventAsync<T>(T @event) where T : DomainEvent;
}

public interface IKafkaProducer
{
    Task PublishAsync<T>(T @event, string topic) where T : DomainEvent;
    Task PublishProductEventAsync<T>(T @event) where T : DomainEvent;
    Task PublishOrderEventAsync<T>(T @event) where T : DomainEvent;
    Task PublishCartEventAsync<T>(T @event) where T : DomainEvent;
    Task PublishAuditEventAsync<T>(T @event) where T : DomainEvent;
}
