namespace DoEcommerce.Infrastructure.Messaging;

public class RabbitMqConfig
{
    public const string ProductEventsExchange = "doecommerce.product.events";
    public const string OrderEventsExchange = "doecommerce.order.events";
    public const string CartEventsExchange = "doecommerce.cart.events";
    public const string NotificationQueue = "doecommerce.notifications";
    public const string InventoryQueue = "doecommerce.inventory";
    public const string AnalyticsQueue = "doecommerce.analytics";

    public static class RoutingKeys
    {
        public const string ProductCreated = "product.created";
        public const string ProductUpdated = "product.updated";
        public const string ProductStockUpdated = "product.stock.updated";
        public const string ProductDeactivated = "product.deactivated";

        public const string OrderCreated = "order.created";
        public const string OrderConfirmed = "order.confirmed";
        public const string OrderShipped = "order.shipped";
        public const string OrderDelivered = "order.delivered";
        public const string OrderCancelled = "order.cancelled";

        public const string ItemAddedToCart = "cart.item.added";
        public const string ItemRemovedFromCart = "cart.item.removed";
        public const string CartCleared = "cart.cleared";
        public const string CartAbandoned = "cart.abandoned";
    }

    public static class Queues
    {
        public const string EmailNotifications = "doecommerce.email.notifications";
        public const string InventoryManagement = "doecommerce.inventory.management";
        public const string OrderProcessing = "doecommerce.order.processing";
        public const string AnalyticsEvents = "doecommerce.analytics.events";
        public const string CartMonitoring = "doecommerce.cart.monitoring";
    }
}
