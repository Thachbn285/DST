using DoEcommerce.Domain.Events;
using DoEcommerce.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace DoEcommerce.Infrastructure.Messaging;

public class RabbitMqPublisher : IRabbitMqPublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMqPublisher> _logger;

    public RabbitMqPublisher(IConfiguration configuration, ILogger<RabbitMqPublisher> logger)
    {
        _logger = logger;
        var factory = new ConnectionFactory()
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = configuration["RabbitMQ:UserName"] ?? "guest",
            Password = configuration["RabbitMQ:Password"] ?? "guest",
            VirtualHost = configuration["RabbitMQ:VirtualHost"] ?? "/"
        };

        try
        {
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            // Declare exchanges
            _channel.ExchangeDeclare(RabbitMqConfig.ProductEventsExchange, ExchangeType.Topic, durable: true);
            _channel.ExchangeDeclare(RabbitMqConfig.OrderEventsExchange, ExchangeType.Topic, durable: true);
            _channel.ExchangeDeclare(RabbitMqConfig.CartEventsExchange, ExchangeType.Topic, durable: true);

            // Declare queues
            _channel.QueueDeclare(RabbitMqConfig.Queues.EmailNotifications, durable: true, exclusive: false, autoDelete: false);
            _channel.QueueDeclare(RabbitMqConfig.Queues.InventoryManagement, durable: true, exclusive: false, autoDelete: false);
            _channel.QueueDeclare(RabbitMqConfig.Queues.OrderProcessing, durable: true, exclusive: false, autoDelete: false);
            _channel.QueueDeclare(RabbitMqConfig.Queues.AnalyticsEvents, durable: true, exclusive: false, autoDelete: false);
            _channel.QueueDeclare(RabbitMqConfig.Queues.CartMonitoring, durable: true, exclusive: false, autoDelete: false);

            // Bind queues to exchanges
            _channel.QueueBind(RabbitMqConfig.Queues.EmailNotifications, RabbitMqConfig.OrderEventsExchange, RabbitMqConfig.RoutingKeys.OrderCreated);
            _channel.QueueBind(RabbitMqConfig.Queues.EmailNotifications, RabbitMqConfig.OrderEventsExchange, RabbitMqConfig.RoutingKeys.OrderShipped);
            _channel.QueueBind(RabbitMqConfig.Queues.EmailNotifications, RabbitMqConfig.OrderEventsExchange, RabbitMqConfig.RoutingKeys.OrderDelivered);
            _channel.QueueBind(RabbitMqConfig.Queues.EmailNotifications, RabbitMqConfig.CartEventsExchange, RabbitMqConfig.RoutingKeys.CartAbandoned);

            _channel.QueueBind(RabbitMqConfig.Queues.InventoryManagement, RabbitMqConfig.ProductEventsExchange, RabbitMqConfig.RoutingKeys.ProductCreated);
            _channel.QueueBind(RabbitMqConfig.Queues.InventoryManagement, RabbitMqConfig.ProductEventsExchange, RabbitMqConfig.RoutingKeys.ProductStockUpdated);
            _channel.QueueBind(RabbitMqConfig.Queues.InventoryManagement, RabbitMqConfig.OrderEventsExchange, RabbitMqConfig.RoutingKeys.OrderConfirmed);

            _channel.QueueBind(RabbitMqConfig.Queues.OrderProcessing, RabbitMqConfig.OrderEventsExchange, RabbitMqConfig.RoutingKeys.OrderCreated);
            _channel.QueueBind(RabbitMqConfig.Queues.OrderProcessing, RabbitMqConfig.OrderEventsExchange, RabbitMqConfig.RoutingKeys.OrderConfirmed);

            _channel.QueueBind(RabbitMqConfig.Queues.AnalyticsEvents, RabbitMqConfig.ProductEventsExchange, "#");
            _channel.QueueBind(RabbitMqConfig.Queues.AnalyticsEvents, RabbitMqConfig.OrderEventsExchange, "#");
            _channel.QueueBind(RabbitMqConfig.Queues.AnalyticsEvents, RabbitMqConfig.CartEventsExchange, "#");

            _channel.QueueBind(RabbitMqConfig.Queues.CartMonitoring, RabbitMqConfig.CartEventsExchange, "#");

            _logger.LogInformation("RabbitMQ publisher initialized successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize RabbitMQ publisher");
            throw;
        }
    }

    public async Task PublishAsync<T>(T @event, string exchange, string routingKey) where T : DomainEvent
    {
        try
        {
            var message = JsonConvert.SerializeObject(@event);
            var body = Encoding.UTF8.GetBytes(message);

            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.MessageId = @event.Id.ToString();
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            properties.ContentType = "application/json";
            properties.Headers = new Dictionary<string, object>
            {
                ["EventType"] = typeof(T).Name,
                ["EventOccurredOn"] = @event.OccurredOn.ToString("O")
            };

            _channel.BasicPublish(exchange: exchange, routingKey: routingKey, basicProperties: properties, body: body);

            _logger.LogInformation("Published event {EventType} with ID {EventId} to exchange {Exchange} with routing key {RoutingKey}", 
                typeof(T).Name, @event.Id, exchange, routingKey);

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish event {EventType} with ID {EventId}", typeof(T).Name, @event.Id);
            throw;
        }
    }

    public async Task PublishProductEventAsync<T>(T @event) where T : DomainEvent
    {
        var routingKey = @event switch
        {
            ProductCreatedEvent => RabbitMqConfig.RoutingKeys.ProductCreated,
            ProductUpdatedEvent => RabbitMqConfig.RoutingKeys.ProductUpdated,
            ProductStockUpdatedEvent => RabbitMqConfig.RoutingKeys.ProductStockUpdated,
            ProductDeactivatedEvent => RabbitMqConfig.RoutingKeys.ProductDeactivated,
            _ => throw new ArgumentException($"Unknown product event type: {typeof(T).Name}")
        };

        await PublishAsync(@event, RabbitMqConfig.ProductEventsExchange, routingKey);
    }

    public async Task PublishOrderEventAsync<T>(T @event) where T : DomainEvent
    {
        var routingKey = @event switch
        {
            OrderCreatedEvent => RabbitMqConfig.RoutingKeys.OrderCreated,
            OrderConfirmedEvent => RabbitMqConfig.RoutingKeys.OrderConfirmed,
            OrderShippedEvent => RabbitMqConfig.RoutingKeys.OrderShipped,
            OrderDeliveredEvent => RabbitMqConfig.RoutingKeys.OrderDelivered,
            OrderCancelledEvent => RabbitMqConfig.RoutingKeys.OrderCancelled,
            _ => throw new ArgumentException($"Unknown order event type: {typeof(T).Name}")
        };

        await PublishAsync(@event, RabbitMqConfig.OrderEventsExchange, routingKey);
    }

    public async Task PublishCartEventAsync<T>(T @event) where T : DomainEvent
    {
        var routingKey = @event switch
        {
            ItemAddedToCartEvent => RabbitMqConfig.RoutingKeys.ItemAddedToCart,
            ItemRemovedFromCartEvent => RabbitMqConfig.RoutingKeys.ItemRemovedFromCart,
            CartClearedEvent => RabbitMqConfig.RoutingKeys.CartCleared,
            CartAbandonedEvent => RabbitMqConfig.RoutingKeys.CartAbandoned,
            _ => throw new ArgumentException($"Unknown cart event type: {typeof(T).Name}")
        };

        await PublishAsync(@event, RabbitMqConfig.CartEventsExchange, routingKey);
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}
