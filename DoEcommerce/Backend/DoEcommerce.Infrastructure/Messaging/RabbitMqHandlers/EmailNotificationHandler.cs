using DoEcommerce.Domain.Events;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Threading.Channels;

namespace DoEcommerce.Infrastructure.Messaging.RabbitMqHandlers;

public class EmailNotificationHandler : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<EmailNotificationHandler> _logger;
    private readonly string _queueName = RabbitMqConfig.Queues.EmailNotifications;

    public EmailNotificationHandler(IConfiguration configuration, ILogger<EmailNotificationHandler> logger)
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

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.QueueDeclare(_queueName, durable: true, exclusive: false, autoDelete: false);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.Register(() =>
        {
            _logger.LogInformation("Email notification handler is stopping.");
            _channel.Close();
            _connection.Close();
        });

        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += async (ch, ea) =>
        {
            var content = Encoding.UTF8.GetString(ea.Body.ToArray());

            try
            {
                _logger.LogInformation("Received message from queue {Queue}: {Content}", _queueName, content);

                var eventType = ea.BasicProperties.Headers?.FirstOrDefault(x => x.Key == "EventType").Value as byte[];
                var eventTypeName = eventType != null ? Encoding.UTF8.GetString(eventType) : "Unknown";

                switch (eventTypeName)
                {
                    case nameof(OrderCreatedEvent):
                        await HandleOrderCreated(content);
                        break;
                    case nameof(OrderShippedEvent):
                        await HandleOrderShipped(content);
                        break;
                    case nameof(OrderDeliveredEvent):
                        await HandleOrderDelivered(content);
                        break;
                    case nameof(CartAbandonedEvent):
                        await HandleCartAbandoned(content);
                        break;
                    default:
                        _logger.LogWarning("Unknown event type: {EventType}", eventTypeName);
                        break;
                }

                _channel.BasicAck(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message from queue {Queue}", _queueName);
                _channel.BasicNack(ea.DeliveryTag, false, false);
            }
        };

        _channel.BasicConsume(_queueName, false, consumer);

        _logger.LogInformation("Email notification handler started. Listening on queue: {Queue}", _queueName);

        return Task.CompletedTask;
    }

    private async Task HandleOrderCreated(string content)
    {
        var orderEvent = JsonConvert.DeserializeObject<OrderCreatedEvent>(content);

        _logger.LogInformation("Sending order confirmation email for Order {OrderId} to {UserEmail}",
            orderEvent.OrderId, orderEvent.UserEmail);

        // Simulate sending email
        await Task.Delay(1000);

        _logger.LogInformation("Order confirmation email sent for Order {OrderId}", orderEvent.OrderId);
    }

    private async Task HandleOrderShipped(string content)
    {
        var orderEvent = JsonConvert.DeserializeObject<OrderShippedEvent>(content);

        _logger.LogInformation("Sending shipping notification email for Order {OrderId} to {UserEmail}, Tracking: {TrackingNumber}",
            orderEvent.OrderId, orderEvent.UserEmail, orderEvent.TrackingNumber);

        // Simulate sending email
        await Task.Delay(1000);

        _logger.LogInformation("Shipping notification email sent for Order {OrderId}", orderEvent.OrderId);
    }

    private async Task HandleOrderDelivered(string content)
    {
        var orderEvent = JsonConvert.DeserializeObject<OrderDeliveredEvent>(content);

        _logger.LogInformation("Sending delivery confirmation email for Order {OrderId} to {UserEmail}",
            orderEvent.OrderId, orderEvent.UserEmail);

        // Simulate sending email
        await Task.Delay(1000);

        _logger.LogInformation("Delivery confirmation email sent for Order {OrderId}", orderEvent.OrderId);
    }

    private async Task HandleCartAbandoned(string content)
    {
        var cartEvent = JsonConvert.DeserializeObject<CartAbandonedEvent>(content);

        _logger.LogInformation("Sending cart abandonment reminder email for User {UserId}, Items: {ItemCount}, Value: {TotalValue:C}",
            cartEvent.UserId, cartEvent.ItemCount, cartEvent.TotalValue);

        // Simulate sending email
        await Task.Delay(1000);

        _logger.LogInformation("Cart abandonment reminder email sent for User {UserId}", cartEvent.UserId);
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}
