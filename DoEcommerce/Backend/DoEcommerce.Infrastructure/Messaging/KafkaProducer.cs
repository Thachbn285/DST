using DoEcommerce.Domain.Events;
using DoEcommerce.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Confluent.Kafka;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace DoEcommerce.Infrastructure.Messaging;

public class KafkaProducer : IKafkaProducer, IDisposable
{
    private readonly IProducer<Null, string> _producer;
    private readonly ILogger<KafkaProducer> _logger;

    public KafkaProducer(IConfiguration configuration, ILogger<KafkaProducer> logger)
    {
        _logger = logger;

        var producerConfig = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"] ?? KafkaConfig.BootstrapServers,
            ClientId = "doecommerce-api-producer",
            Acks = Acks.All,
            EnableIdempotence = true,
            MaxInFlight = 5,
            MessageSendMaxRetries = 3,
            RetryBackoffMs = 1000,
            RequestTimeoutMs = 30000
        };

        try
        {
            _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
            _logger.LogInformation("Kafka producer initialized successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize Kafka producer");
            throw;
        }
    }

    public async Task PublishAsync<T>(T @event, string topic) where T : DomainEvent
    {
        try
        {
            var message = JsonConvert.SerializeObject(@event);

            var headers = new Headers
            {
                { "EventType", Encoding.UTF8.GetBytes(typeof(T).Name) },
                { "EventId", Encoding.UTF8.GetBytes(@event.Id.ToString()) },
                { "EventOccurredOn", Encoding.UTF8.GetBytes(@event.OccurredOn.ToString("O")) },
                { "Source", Encoding.UTF8.GetBytes("DoEcommerce.API") },
                { "Version", Encoding.UTF8.GetBytes("1.0") }
            };

            var kafkaMessage = new Message<Null, string>
            {
                Value = message,
                Headers = headers,
                Timestamp = new Timestamp(DateTimeOffset.UtcNow)
            };

            var deliveryResult = await _producer.ProduceAsync(topic, kafkaMessage);

            _logger.LogInformation("Published event {EventType} with ID {EventId} to topic {Topic} at partition {Partition}, offset {Offset}",
                typeof(T).Name, @event.Id, topic, deliveryResult.Partition, deliveryResult.Offset);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish event {EventType} with ID {EventId} to topic {Topic}",
                typeof(T).Name, @event.Id, topic);
            throw;
        }
    }

    public async Task PublishProductEventAsync<T>(T @event) where T : DomainEvent
    {
        await PublishAsync(@event, KafkaConfig.Topics.ProductEvents);
    }

    public async Task PublishOrderEventAsync<T>(T @event) where T : DomainEvent
    {
        await PublishAsync(@event, KafkaConfig.Topics.OrderEvents);
    }

    public async Task PublishCartEventAsync<T>(T @event) where T : DomainEvent
    {
        await PublishAsync(@event, KafkaConfig.Topics.CartEvents);
    }

    public async Task PublishAuditEventAsync<T>(T @event) where T : DomainEvent
    {
        await PublishAsync(@event, KafkaConfig.Topics.AuditEvents);
    }

    public void Dispose()
    {
        _producer?.Dispose();
    }
}
