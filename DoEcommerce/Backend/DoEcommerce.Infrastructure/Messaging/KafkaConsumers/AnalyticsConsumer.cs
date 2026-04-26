using DoEcommerce.Domain.Events;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Confluent.Kafka;
using System.Text;

namespace DoEcommerce.Infrastructure.Messaging.KafkaConsumers;

public class AnalyticsConsumer : BackgroundService
{
    private readonly IConsumer<Ignore, string> _consumer;
    private readonly ILogger<AnalyticsConsumer> _logger;

    public AnalyticsConsumer(IConfiguration configuration, ILogger<AnalyticsConsumer> logger)
    {
        _logger = logger;

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"] ?? KafkaConfig.BootstrapServers,
            GroupId = KafkaConfig.ConsumerGroups.AnalyticsService,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false,
            MaxPollIntervalMs = 300000,
            SessionTimeoutMs = 30000,
            HeartbeatIntervalMs = 3000,
            ClientId = "doecommerce-analytics-consumer"
        };

        _consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();
        _consumer.Subscribe(new[] { 
            KafkaConfig.Topics.ProductEvents, 
            KafkaConfig.Topics.OrderEvents, 
            KafkaConfig.Topics.CartEvents 
        });

        _logger.LogInformation("Kafka analytics consumer initialized");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Analytics consumer started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var consumeResult = _consumer.Consume(stoppingToken);
                
                if (consumeResult != null)
                {
                    await ProcessMessage(consumeResult.Message.Value, consumeResult.Topic, consumeResult.Headers);
                    _consumer.Commit(consumeResult);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Analytics consumer stopping");
                break;
            }
            catch (ConsumeException ex)
            {
                _logger.LogError(ex, "Error consuming message from Kafka");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in analytics consumer");
                await Task.Delay(1000, stoppingToken);
            }
        }

        _consumer.Close();
    }

    private async Task ProcessMessage(string message, string topic, Headers headers)
    {
        try
        {
            var eventType = GetHeaderValue(headers, "EventType");
            var eventId = GetHeaderValue(headers, "EventId");
            var eventOccurredOn = GetHeaderValue(headers, "EventOccurredOn");

            _logger.LogInformation("Processing analytics event {EventType} from topic {Topic}", eventType, topic);

            switch (topic)
            {
                case KafkaConfig.Topics.ProductEvents:
                    await ProcessProductEvent(message, eventType);
                    break;
                case KafkaConfig.Topics.OrderEvents:
                    await ProcessOrderEvent(message, eventType);
                    break;
                case KafkaConfig.Topics.CartEvents:
                    await ProcessCartEvent(message, eventType);
                    break;
                default:
                    _logger.LogWarning("Unknown topic: {Topic}", topic);
                    break;
            }

            // Store analytics data (simulated)
            await StoreAnalyticsData(eventType, eventId, eventOccurredOn, topic, message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing analytics message from topic {Topic}", topic);
        }
    }

    private async Task ProcessProductEvent(string message, string eventType)
    {
        switch (eventType)
        {
            case nameof(ProductCreatedEvent):
                var productCreated = JsonConvert.DeserializeObject<ProductCreatedEvent>(message);
                _logger.LogInformation("Analytics: New product created - {ProductName} in {Category}", 
                    productCreated.ProductName, productCreated.Category);
                break;
            case nameof(ProductUpdatedEvent):
                var productUpdated = JsonConvert.DeserializeObject<ProductUpdatedEvent>(message);
                _logger.LogInformation("Analytics: Product updated - {ProductName}", productUpdated.ProductName);
                break;
            case nameof(ProductStockUpdatedEvent):
                var stockUpdated = JsonConvert.DeserializeObject<ProductStockUpdatedEvent>(message);
                _logger.LogInformation("Analytics: Stock updated for {ProductName} - Change: {QuantityChange}", 
                    stockUpdated.ProductName, stockUpdated.QuantityChange);
                break;
            case nameof(ProductDeactivatedEvent):
                var productDeactivated = JsonConvert.DeserializeObject<ProductDeactivatedEvent>(message);
                _logger.LogInformation("Analytics: Product deactivated - {ProductName}", productDeactivated.ProductName);
                break;
        }

        await Task.CompletedTask;
    }

    private async Task ProcessOrderEvent(string message, string eventType)
    {
        switch (eventType)
        {
            case nameof(OrderCreatedEvent):
                var orderCreated = JsonConvert.DeserializeObject<OrderCreatedEvent>(message);
                _logger.LogInformation("Analytics: Order created - OrderId: {OrderId}, Total: {TotalAmount:C}, Items: {ItemCount}", 
                    orderCreated.OrderId, orderCreated.TotalAmount, orderCreated.Items.Count);
                break;
            case nameof(OrderConfirmedEvent):
                var orderConfirmed = JsonConvert.DeserializeObject<OrderConfirmedEvent>(message);
                _logger.LogInformation("Analytics: Order confirmed - OrderId: {OrderId}", orderConfirmed.OrderId);
                break;
            case nameof(OrderShippedEvent):
                var orderShipped = JsonConvert.DeserializeObject<OrderShippedEvent>(message);
                _logger.LogInformation("Analytics: Order shipped - OrderId: {OrderId}, Tracking: {TrackingNumber}", 
                    orderShipped.OrderId, orderShipped.TrackingNumber);
                break;
            case nameof(OrderDeliveredEvent):
                var orderDelivered = JsonConvert.DeserializeObject<OrderDeliveredEvent>(message);
                _logger.LogInformation("Analytics: Order delivered - OrderId: {OrderId}", orderDelivered.OrderId);
                break;
            case nameof(OrderCancelledEvent):
                var orderCancelled = JsonConvert.DeserializeObject<OrderCancelledEvent>(message);
                _logger.LogInformation("Analytics: Order cancelled - OrderId: {OrderId}, Reason: {Reason}", 
                    orderCancelled.OrderId, orderCancelled.Reason);
                break;
        }

        await Task.CompletedTask;
    }

    private async Task ProcessCartEvent(string message, string eventType)
    {
        switch (eventType)
        {
            case nameof(ItemAddedToCartEvent):
                var itemAdded = JsonConvert.DeserializeObject<ItemAddedToCartEvent>(message);
                _logger.LogInformation("Analytics: Item added to cart - User: {UserId}, Product: {ProductName}, Qty: {Quantity}", 
                    itemAdded.UserId, itemAdded.ProductName, itemAdded.Quantity);
                break;
            case nameof(ItemRemovedFromCartEvent):
                var itemRemoved = JsonConvert.DeserializeObject<ItemRemovedFromCartEvent>(message);
                _logger.LogInformation("Analytics: Item removed from cart - User: {UserId}, Product: {ProductName}, Qty: {Quantity}", 
                    itemRemoved.UserId, itemRemoved.ProductName, itemRemoved.Quantity);
                break;
            case nameof(CartClearedEvent):
                var cartCleared = JsonConvert.DeserializeObject<CartClearedEvent>(message);
                _logger.LogInformation("Analytics: Cart cleared - User: {UserId}, Items: {ItemCount}, Value: {TotalValue:C}", 
                    cartCleared.UserId, cartCleared.ItemCount, cartCleared.TotalValue);
                break;
            case nameof(CartAbandonedEvent):
                var cartAbandoned = JsonConvert.DeserializeObject<CartAbandonedEvent>(message);
                _logger.LogInformation("Analytics: Cart abandoned - User: {UserId}, Items: {ItemCount}, Value: {TotalValue:C}", 
                    cartAbandoned.UserId, cartAbandoned.ItemCount, cartAbandoned.TotalValue);
                break;
        }

        await Task.CompletedTask;
    }

    private async Task StoreAnalyticsData(string eventType, string eventId, string eventOccurredOn, string topic, string message)
    {
        // Simulate storing analytics data
        await Task.Delay(100);
        
        _logger.LogDebug("Stored analytics data for event {EventType} with ID {EventId}", eventType, eventId);
    }

    private static string? GetHeaderValue(Headers headers, string key)
    {
        if (headers != null && headers.TryGetLastBytes(key, out var value))
        {
            return Encoding.UTF8.GetString(value);
        }
        return null;
    }

    public override void Dispose()
    {
        _consumer?.Close();
        _consumer?.Dispose();
        base.Dispose();
    }
}
