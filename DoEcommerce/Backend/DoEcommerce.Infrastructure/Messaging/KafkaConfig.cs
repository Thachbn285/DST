namespace DoEcommerce.Infrastructure.Messaging;

public class KafkaConfig
{
    public const string BootstrapServers = "localhost:9092";
    
    public static class Topics
    {
        public const string ProductEvents = "doecommerce-product-events";
        public const string OrderEvents = "doecommerce-order-events";
        public const string CartEvents = "doecommerce-cart-events";
        public const string UserEvents = "doecommerce-user-events";
        public const string AuditEvents = "doecommerce-audit-events";
        public const string AnalyticsEvents = "doecommerce-analytics-events";
    }

    public static class ConsumerGroups
    {
        public const string EmailService = "email-service-group";
        public const string InventoryService = "inventory-service-group";
        public const string AnalyticsService = "analytics-service-group";
        public const string AuditService = "audit-service-group";
        public const string NotificationService = "notification-service-group";
    }
}
