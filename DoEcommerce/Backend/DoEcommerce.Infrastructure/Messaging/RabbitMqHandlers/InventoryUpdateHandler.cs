using DoEcommerce.Domain.Events;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace DoEcommerce.Infrastructure.Messaging.RabbitMqHandlers;

public class InventoryUpdateHandler : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<InventoryUpdateHandler> _logger;
    private readonly string _queueName = RabbitMqConfig.Queues.InventoryManagement;

    public InventoryUpdateHandler(IConfiguration configuration, ILogger<InventoryUpdateHandler> logger)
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
            _logger.LogInformation("Inventory update handler is stopping.");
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
                    case nameof(ProductCreatedEvent):
                        await HandleProductCreated(content);
                        break;
                    case nameof(ProductStockUpdatedEvent):
                        await HandleProductStockUpdated(content);
                        break;
                    case nameof(OrderConfirmedEvent):
                        await HandleOrderConfirmed(content);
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

        _logger.LogInformation("Inventory update handler started. Listening on queue: {Queue}", _queueName);

        return Task.CompletedTask;
    }

    private async Task HandleProductCreated(string content)
    {
        var productEvent = JsonConvert.DeserializeObject<ProductCreatedEvent>(content);

        _logger.LogInformation("Creating inventory record for new Product {ProductId} - {ProductName}, Stock: {StockQuantity}",
            productEvent.ProductId, productEvent.ProductName, productEvent.StockQuantity);

        // Simulate inventory system integration
        await Task.Delay(500);

        _logger.LogInformation("Inventory record created for Product {ProductId}", productEvent.ProductId);
    }

    private async Task HandleProductStockUpdated(string content)
    {
        var stockEvent = JsonConvert.DeserializeObject<ProductStockUpdatedEvent>(content);

        _logger.LogInformation("Updating inventory for Product {ProductId} - {ProductName}, Stock change: {OldStock} -> {NewStock} (Change: {QuantityChange})",
            stockEvent.ProductId, stockEvent.ProductName, stockEvent.OldStockQuantity,
            stockEvent.NewStockQuantity, stockEvent.QuantityChange);

        // Simulate inventory system update
        await Task.Delay(500);

        // Check if stock is low and trigger reorder alert
        if (stockEvent.NewStockQuantity < 10)
        {
            _logger.LogWarning("LOW STOCK ALERT: Product {ProductId} - {ProductName} has only {NewStock} units left",
                stockEvent.ProductId, stockEvent.ProductName, stockEvent.NewStockQuantity);
        }

        _logger.LogInformation("Inventory updated for Product {ProductId}", stockEvent.ProductId);
    }

    private async Task HandleOrderConfirmed(string content)
    {
        var orderEvent = JsonConvert.DeserializeObject<OrderConfirmedEvent>(content);

        _logger.LogInformation("Reserving inventory for Order {OrderId}, Total: {TotalAmount:C}",
            orderEvent.OrderId, orderEvent.TotalAmount);

        // Simulate inventory reservation
        await Task.Delay(1000);

        _logger.LogInformation("Inventory reserved for Order {OrderId}", orderEvent.OrderId);
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}
