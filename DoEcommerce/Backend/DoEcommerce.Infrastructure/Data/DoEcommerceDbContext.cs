using DoEcommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DoEcommerce.Infrastructure.Data;

public class DoEcommerceDbContext : DbContext
{
    public DoEcommerceDbContext(DbContextOptions<DoEcommerceDbContext> options)
        : base(options)
    {
    }

    // Core entities
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<ShoppingCart> ShoppingCarts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }

    // Inventory Management entities
    public DbSet<Warehouse> Warehouses { get; set; }
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
    public DbSet<StockMovement> StockMovements { get; set; }
    public DbSet<InventoryAlert> InventoryAlerts { get; set; }
    public DbSet<SupplierProduct> SupplierProducts { get; set; }

    // Shipping & Logistics entities
    public DbSet<ShippingProvider> ShippingProviders { get; set; }
    public DbSet<ShippingRate> ShippingRates { get; set; }
    public DbSet<Shipment> Shipments { get; set; }
    public DbSet<ShipmentTracking> ShipmentTrackings { get; set; }
    public DbSet<ShipmentItem> ShipmentItems { get; set; }

    // Marketing & Promotions entities
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<CouponUsage> CouponUsages { get; set; }
    public DbSet<CouponCustomerUsage> CouponCustomerUsages { get; set; }
    public DbSet<Campaign> Campaigns { get; set; }
    public DbSet<CampaignProduct> CampaignProducts { get; set; }
    public DbSet<CampaignMetric> CampaignMetrics { get; set; }
    public DbSet<ProductRecommendation> ProductRecommendations { get; set; }
    public DbSet<UserBehavior> UserBehaviors { get; set; }

    // Search & SEO entities
    public DbSet<SearchQuery> SearchQueries { get; set; }
    public DbSet<SearchResult> SearchResults { get; set; }
    public DbSet<SearchFilter> SearchFilters { get; set; }
    public DbSet<SearchFilterOption> SearchFilterOptions { get; set; }
    public DbSet<SeoMetadata> SeoMetadata { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasMany(e => e.OrderItems)
                .WithOne(oi => oi.Product)
                .HasForeignKey(oi => oi.ProductId);

            entity.HasMany(e => e.CartItems)
                .WithOne(ci => ci.Product)
                .HasForeignKey(ci => ci.ProductId);
        });

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasMany(e => e.Products)
                .WithOne()
                .HasForeignKey("CategoryId")
                .OnDelete(DeleteBehavior.Restrict);
        });

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasMany(e => e.Orders)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.UserId);

            entity.HasOne(e => e.ShoppingCart)
                .WithOne(sc => sc.User)
                .HasForeignKey<ShoppingCart>(sc => sc.UserId);
        });

        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.ShippingAddress).IsRequired().HasMaxLength(500);
            entity.Property(e => e.PaymentMethod).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasMany(e => e.Items)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId);
        });

        // OrderItem configuration
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Quantity).IsRequired();
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        // ShoppingCart configuration
        modelBuilder.Entity<ShoppingCart>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasMany(e => e.Items)
                .WithOne(ci => ci.ShoppingCart)
                .HasForeignKey(ci => ci.ShoppingCartId);
        });

        // CartItem configuration
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Quantity).IsRequired();
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        // Inventory Management configurations
        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.State).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.StorageCapacity).HasPrecision(18, 2);
            entity.Property(e => e.CurrentUtilization).HasPrecision(18, 2);
            entity.HasIndex(e => e.Code).IsUnique();
        });

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.BinLocation).HasMaxLength(50);
            entity.Property(e => e.CostPerUnit).HasPrecision(18, 2);
            entity.HasIndex(e => new { e.ProductId, e.WarehouseId }).IsUnique();
            entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
            entity.HasOne(e => e.Warehouse).WithMany(e => e.InventoryItems).HasForeignKey(e => e.WarehouseId);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ContactPerson).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.State).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.Website).HasMaxLength(200);
            entity.Property(e => e.TaxId).HasMaxLength(50);
            entity.Property(e => e.PaymentTerms).HasMaxLength(100);
            entity.Property(e => e.AverageRating).HasPrecision(3, 2);
            entity.HasIndex(e => e.Code).IsUnique();
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
            entity.Property(e => e.ShippingCost).HasPrecision(18, 2);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.PaymentStatus).HasMaxLength(20);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.OrderNumber).IsUnique();
            entity.HasOne(e => e.Supplier).WithMany(e => e.PurchaseOrders).HasForeignKey(e => e.SupplierId);
        });

        modelBuilder.Entity<PurchaseOrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.TaxAmount).HasPrecision(18, 2);
            entity.HasOne(e => e.PurchaseOrder).WithMany(e => e.Items).HasForeignKey(e => e.PurchaseOrderId);
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MovementType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Reason).IsRequired().HasMaxLength(500);
            entity.Property(e => e.ReferenceNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.UnitCost).HasPrecision(18, 2);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
            entity.HasOne(e => e.Warehouse).WithMany(e => e.StockMovements).HasForeignKey(e => e.WarehouseId);
        });

        modelBuilder.Entity<InventoryAlert>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AlertType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Message).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Severity).IsRequired().HasMaxLength(20);
            entity.Property(e => e.AcknowledgedBy).HasMaxLength(100);
            entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
            entity.HasOne(e => e.Warehouse).WithMany().HasForeignKey(e => e.WarehouseId);
        });

        modelBuilder.Entity<SupplierProduct>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SupplierProductCode).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.BulkPrice).HasPrecision(18, 2);
            entity.HasIndex(e => new { e.SupplierId, e.ProductId }).IsUnique();
            entity.HasOne(e => e.Supplier).WithMany(e => e.Products).HasForeignKey(e => e.SupplierId);
            entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
        });

        // Shipping & Logistics configurations
        modelBuilder.Entity<ShippingProvider>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ApiUrl).HasMaxLength(500);
            entity.Property(e => e.ContactEmail).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.DefaultRate).HasPrecision(18, 2);
            entity.Property(e => e.RateCalculationMethod).HasMaxLength(50);
            entity.Property(e => e.SupportedCountries).HasMaxLength(500);
            entity.HasIndex(e => e.Code).IsUnique();
        });

        modelBuilder.Entity<ShippingRate>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OriginCountry).HasMaxLength(10);
            entity.Property(e => e.DestinationCountry).HasMaxLength(10);
            entity.Property(e => e.BaseRate).HasPrecision(18, 2);
            entity.Property(e => e.RatePerKg).HasPrecision(18, 2);
            entity.Property(e => e.RatePerKm).HasPrecision(18, 2);
            entity.Property(e => e.MinimumCharge).HasPrecision(18, 2);
            entity.Property(e => e.MaximumCharge).HasPrecision(18, 2);
            entity.Property(e => e.FreeShippingThreshold).HasPrecision(18, 2);
            entity.Property(e => e.RateType).IsRequired().HasMaxLength(50);
            entity.HasOne(e => e.ShippingProvider).WithMany(e => e.ShippingRates).HasForeignKey(e => e.ShippingProviderId);
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TrackingNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CarrierName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ServiceType).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
            entity.Property(e => e.ShippingCost).HasPrecision(18, 2);
            entity.Property(e => e.Weight).HasPrecision(10, 3);
            entity.Property(e => e.DimensionsLength).HasPrecision(10, 2);
            entity.Property(e => e.DimensionsWidth).HasPrecision(10, 2);
            entity.Property(e => e.DimensionsHeight).HasPrecision(10, 2);
            entity.Property(e => e.OriginAddress).IsRequired().HasMaxLength(500);
            entity.Property(e => e.DestinationAddress).IsRequired().HasMaxLength(500);
            entity.Property(e => e.OriginContactName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DestinationContactName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.OriginContactPhone).IsRequired().HasMaxLength(20);
            entity.Property(e => e.DestinationContactPhone).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.TrackingNumber).IsUnique();
            entity.HasOne(e => e.Order).WithMany().HasForeignKey(e => e.OrderId);
            entity.HasOne(e => e.ShippingProvider).WithMany(e => e.Shipments).HasForeignKey(e => e.ShippingProviderId);
        });

        modelBuilder.Entity<ShipmentTracking>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TrackingNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.HasOne(e => e.Shipment).WithMany(e => e.TrackingEvents).HasForeignKey(e => e.ShipmentId);
        });

        modelBuilder.Entity<ShipmentItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.Weight).HasPrecision(10, 3);
            entity.Property(e => e.DimensionsLength).HasPrecision(10, 2);
            entity.Property(e => e.DimensionsWidth).HasPrecision(10, 2);
            entity.Property(e => e.DimensionsHeight).HasPrecision(10, 2);
            entity.Property(e => e.SKU).HasMaxLength(50);
            entity.HasOne(e => e.Shipment).WithMany(e => e.Items).HasForeignKey(e => e.ShipmentId);
        });

        // Marketing & Promotions configurations
        modelBuilder.Entity<Coupon>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.DiscountType).IsRequired().HasMaxLength(20);
            entity.Property(e => e.DiscountValue).HasPrecision(18, 2);
            entity.Property(e => e.MinimumOrderAmount).HasPrecision(18, 2);
            entity.Property(e => e.MaximumDiscountAmount).HasPrecision(18, 2);
            entity.HasIndex(e => e.Code).IsUnique();
        });

        modelBuilder.Entity<CouponUsage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DiscountAmount).HasPrecision(18, 2);
            entity.HasOne(e => e.Coupon).WithMany(e => e.CouponUsages).HasForeignKey(e => e.CouponId);
            entity.HasOne(e => e.Order).WithMany().HasForeignKey(e => e.OrderId);
        });

        modelBuilder.Entity<CouponCustomerUsage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.CouponId, e.CustomerId }).IsUnique();
            entity.HasOne(e => e.Coupon).WithMany(e => e.CustomerUsages).HasForeignKey(e => e.CouponId);
        });

        modelBuilder.Entity<Campaign>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.CampaignType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Budget).HasPrecision(18, 2);
            entity.Property(e => e.Spent).HasPrecision(18, 2);
            entity.Property(e => e.TargetAudience).HasMaxLength(500);
            entity.Property(e => e.BannerImageUrl).HasMaxLength(500);
            entity.Property(e => e.LandingPageUrl).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Revenue).HasPrecision(18, 2);
        });

        modelBuilder.Entity<CampaignProduct>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DiscountPercentage).HasPrecision(5, 2);
            entity.HasOne(e => e.Campaign).WithMany(e => e.CampaignProducts).HasForeignKey(e => e.CampaignId);
            entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
        });

        modelBuilder.Entity<CampaignMetric>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MetricType).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Cost).HasPrecision(18, 2);
            entity.Property(e => e.Revenue).HasPrecision(18, 2);
            entity.HasOne(e => e.Campaign).WithMany(e => e.Metrics).HasForeignKey(e => e.CampaignId);
        });

        modelBuilder.Entity<ProductRecommendation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RecommendationType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Score).HasPrecision(5, 4);
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId);
            entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
            entity.HasOne(e => e.RecommendedProduct).WithMany().HasForeignKey(e => e.RecommendedProductId);
        });

        modelBuilder.Entity<UserBehavior>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.BehaviorType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.SessionId).HasMaxLength(100);
            entity.Property(e => e.Source).HasMaxLength(100);
            entity.Property(e => e.Value).HasPrecision(18, 2);
            entity.Property(e => e.ReferralUrl).HasMaxLength(500);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.Property(e => e.IpAddress).HasMaxLength(45);
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId);
            entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
        });

        // Search & SEO configurations
        modelBuilder.Entity<SearchQuery>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Query).IsRequired().HasMaxLength(500);
            entity.Property(e => e.SessionId).HasMaxLength(100);
            entity.Property(e => e.Filters).HasMaxLength(1000);
            entity.Property(e => e.SortBy).HasMaxLength(100);
            entity.Property(e => e.SortOrder).HasMaxLength(10);
            entity.Property(e => e.Referrer).HasMaxLength(500);
            entity.Property(e => e.ResponseTime).HasPrecision(10, 6);
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId);
        });

        modelBuilder.Entity<SearchResult>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MatchedFields).HasMaxLength(500);
            entity.Property(e => e.HighlightedText).HasMaxLength(1000);
            entity.Property(e => e.RelevanceScore).HasPrecision(5, 4);
            entity.HasOne(e => e.SearchQuery).WithMany(e => e.Results).HasForeignKey(e => e.SearchQueryId);
            entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
        });

        modelBuilder.Entity<SearchFilter>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Field).IsRequired().HasMaxLength(100);
            entity.Property(e => e.DefaultValue).HasMaxLength(500);
            entity.Property(e => e.CategoryIds).HasMaxLength(500);
            entity.Property(e => e.Icon).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<SearchFilterOption>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Value).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Label).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Icon).HasMaxLength(100);
            entity.Property(e => e.Color).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.HasOne(e => e.SearchFilter).WithMany(e => e.FilterOptions).HasForeignKey(e => e.SearchFilterId);
        });

        modelBuilder.Entity<SeoMetadata>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MetaTitle).IsRequired().HasMaxLength(60);
            entity.Property(e => e.MetaDescription).IsRequired().HasMaxLength(160);
            entity.Property(e => e.MetaKeywords).HasMaxLength(200);
            entity.Property(e => e.CanonicalUrl).IsRequired().HasMaxLength(500);
            entity.Property(e => e.OgTitle).HasMaxLength(60);
            entity.Property(e => e.OgDescription).HasMaxLength(160);
            entity.Property(e => e.OgImage).HasMaxLength(500);
            entity.Property(e => e.TwitterTitle).HasMaxLength(60);
            entity.Property(e => e.TwitterDescription).HasMaxLength(160);
            entity.Property(e => e.TwitterImage).HasMaxLength(500);
            entity.Property(e => e.AltText).HasMaxLength(125);
            entity.Property(e => e.FocusKeyword).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.Product).WithOne(e => e.SeoMetadata).HasForeignKey<SeoMetadata>(e => e.ProductId);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new { Id = 1, Name = "Electronics", Description = "Electronic devices and gadgets", ImageUrl = "https://picsum.photos/seed/electronics/300/200.jpg", CreatedAt = DateTime.UtcNow },
            new { Id = 2, Name = "Clothing", Description = "Fashion and apparel", ImageUrl = "https://picsum.photos/seed/clothing/300/200.jpg", CreatedAt = DateTime.UtcNow },
            new { Id = 3, Name = "Home & Garden", Description = "Home improvement and garden supplies", ImageUrl = "https://picsum.photos/seed/home/300/200.jpg", CreatedAt = DateTime.UtcNow },
            new { Id = 4, Name = "Sports", Description = "Sports equipment and accessories", ImageUrl = "https://picsum.photos/seed/sports/300/200.jpg", CreatedAt = DateTime.UtcNow },
            new { Id = 5, Name = "Books", Description = "Books and educational materials", ImageUrl = "https://picsum.photos/seed/books/300/200.jpg", CreatedAt = DateTime.UtcNow },
            new { Id = 6, Name = "Toys", Description = "Toys and games for all ages", ImageUrl = "https://picsum.photos/seed/toys/300/200.jpg", CreatedAt = DateTime.UtcNow }
        );

        // Seed Products
        modelBuilder.Entity<Product>().HasData(
            // Electronics
            new { Id = 1, Name = "iPhone 15 Pro", Description = "Latest iPhone with advanced features and A17 Pro chip", Price = 999.99m, ImageUrl = "https://picsum.photos/seed/iphone15/300/300.jpg", StockQuantity = 50, Category = "Electronics", CreatedAt = DateTime.UtcNow },
            new { Id = 2, Name = "Samsung Galaxy S24", Description = "Premium Android smartphone with AI features", Price = 899.99m, ImageUrl = "https://picsum.photos/seed/galaxys24/300/300.jpg", StockQuantity = 30, Category = "Electronics", CreatedAt = DateTime.UtcNow },
            new { Id = 3, Name = "MacBook Air M3", Description = "Lightweight laptop with M3 chip, 13-inch display", Price = 1299.99m, ImageUrl = "https://picsum.photos/seed/macbookair/300/300.jpg", StockQuantity = 20, Category = "Electronics", CreatedAt = DateTime.UtcNow },
            new { Id = 4, Name = "iPad Pro 12.9", Description = "Professional tablet with M2 chip", Price = 1099.99m, ImageUrl = "https://picsum.photos/seed/ipadpro/300/300.jpg", StockQuantity = 25, Category = "Electronics", CreatedAt = DateTime.UtcNow },
            new { Id = 5, Name = "AirPods Pro", Description = "Active noise cancelling earbuds", Price = 249.99m, ImageUrl = "https://picsum.photos/seed/airpods/300/300.jpg", StockQuantity = 80, Category = "Electronics", CreatedAt = DateTime.UtcNow },
            new { Id = 6, Name = "Sony WH-1000XM5", Description = "Premium noise cancelling headphones", Price = 399.99m, ImageUrl = "https://picsum.photos/seed/sonyheadphones/300/300.jpg", StockQuantity = 40, Category = "Electronics", CreatedAt = DateTime.UtcNow },

            // Clothing
            new { Id = 7, Name = "Nike Air Max 90", Description = "Classic running shoes with Air cushioning", Price = 129.99m, ImageUrl = "https://picsum.photos/seed/airmax90/300/300.jpg", StockQuantity = 100, Category = "Clothing", CreatedAt = DateTime.UtcNow },
            new { Id = 8, Name = "Levi's 501 Jeans", Description = "Original straight fit denim jeans", Price = 79.99m, ImageUrl = "https://picsum.photos/seed/levis501/300/300.jpg", StockQuantity = 75, Category = "Clothing", CreatedAt = DateTime.UtcNow },
            new { Id = 9, Name = "Adidas Hoodie", Description = "Comfortable cotton blend hoodie", Price = 59.99m, ImageUrl = "https://picsum.photos/seed/adidashoodie/300/300.jpg", StockQuantity = 120, Category = "Clothing", CreatedAt = DateTime.UtcNow },
            new { Id = 10, Name = "North Face Jacket", Description = "Waterproof outdoor jacket", Price = 199.99m, ImageUrl = "https://picsum.photos/seed/northface/300/300.jpg", StockQuantity = 60, Category = "Clothing", CreatedAt = DateTime.UtcNow },
            new { Id = 11, Name = "Ray-Ban Aviator", Description = "Classic sunglasses with gold frame", Price = 149.99m, ImageUrl = "https://picsum.photos/seed/rayban/300/300.jpg", StockQuantity = 90, Category = "Clothing", CreatedAt = DateTime.UtcNow },

            // Home & Garden
            new { Id = 12, Name = "Garden Hose Set", Description = "50ft expandable garden hose with nozzle", Price = 29.99m, ImageUrl = "https://picsum.photos/seed/gardenhose/300/300.jpg", StockQuantity = 40, Category = "Home & Garden", CreatedAt = DateTime.UtcNow },
            new { Id = 13, Name = "LED Desk Lamp", Description = "Adjustable LED desk lamp with USB charging", Price = 39.99m, ImageUrl = "https://picsum.photos/seed/desklamp/300/300.jpg", StockQuantity = 65, Category = "Home & Garden", CreatedAt = DateTime.UtcNow },
            new { Id = 14, Name = "Coffee Maker", Description = "Programmable 12-cup coffee maker", Price = 89.99m, ImageUrl = "https://picsum.photos/seed/coffeemaker/300/300.jpg", StockQuantity = 35, Category = "Home & Garden", CreatedAt = DateTime.UtcNow },
            new { Id = 15, Name = "Air Purifier", Description = "HEPA air purifier for large rooms", Price = 199.99m, ImageUrl = "https://picsum.photos/seed/airpurifier/300/300.jpg", StockQuantity = 25, Category = "Home & Garden", CreatedAt = DateTime.UtcNow },

            // Sports
            new { Id = 16, Name = "Yoga Mat Premium", Description = "Non-slip exercise yoga mat", Price = 34.99m, ImageUrl = "https://picsum.photos/seed/yogamat/300/300.jpg", StockQuantity = 150, Category = "Sports", CreatedAt = DateTime.UtcNow },
            new { Id = 17, Name = "Dumbbell Set", Description = "Adjustable dumbbell set 5-50 lbs", Price = 199.99m, ImageUrl = "https://picsum.photos/seed/dumbbells/300/300.jpg", StockQuantity = 30, Category = "Sports", CreatedAt = DateTime.UtcNow },
            new { Id = 18, Name = "Tennis Racket", Description = "Professional grade tennis racket", Price = 129.99m, ImageUrl = "https://picsum.photos/seed/tennisracket/300/300.jpg", StockQuantity = 45, Category = "Sports", CreatedAt = DateTime.UtcNow },
            new { Id = 19, Name = "Basketball", Description = "Official size indoor basketball", Price = 24.99m, ImageUrl = "https://picsum.photos/seed/basketball/300/300.jpg", StockQuantity = 80, Category = "Sports", CreatedAt = DateTime.UtcNow },

            // Books
            new { Id = 20, Name = "The Great Gatsby", Description = "Classic American novel by F. Scott Fitzgerald", Price = 12.99m, ImageUrl = "https://picsum.photos/seed/gatsby/300/300.jpg", StockQuantity = 200, Category = "Books", CreatedAt = DateTime.UtcNow },
            new { Id = 21, Name = "Programming Guide", Description = "Complete guide to modern programming", Price = 49.99m, ImageUrl = "https://picsum.photos/seed/programming/300/300.jpg", StockQuantity = 60, Category = "Books", CreatedAt = DateTime.UtcNow },
            new { Id = 22, Name = "Cookbook Master", Description = "500+ recipes from around the world", Price = 29.99m, ImageUrl = "https://picsum.photos/seed/cookbook/300/300.jpg", StockQuantity = 95, Category = "Books", CreatedAt = DateTime.UtcNow },

            // Toys
            new { Id = 23, Name = "LEGO Creator Set", Description = "3-in-1 building set with 500+ pieces", Price = 49.99m, ImageUrl = "https://picsum.photos/seed/lego/300/300.jpg", StockQuantity = 55, Category = "Toys", CreatedAt = DateTime.UtcNow },
            new { Id = 24, Name = "Remote Control Car", Description = "High-speed RC car with rechargeable battery", Price = 79.99m, ImageUrl = "https://picsum.photos/seed/rccar/300/300.jpg", StockQuantity = 40, Category = "Toys", CreatedAt = DateTime.UtcNow },
            new { Id = 25, Name = "Board Game Collection", Description = "Family board game set for 2-6 players", Price = 39.99m, ImageUrl = "https://picsum.photos/seed/boardgames/300/300.jpg", StockQuantity = 70, Category = "Toys", CreatedAt = DateTime.UtcNow }
        );

        // Seed Users
        modelBuilder.Entity<User>().HasData(
            new { Id = 1, Username = "admin", Email = "admin@doecommerce.com", PasswordHash = "$2a$11$DummyHashForDemo", FirstName = "Admin", LastName = "User", PhoneNumber = "+1234567890", Address = "123 Admin St, Admin City, AC 12345", Role = UserRole.Admin, CreatedAt = DateTime.UtcNow, IsActive = true },
            new { Id = 2, Username = "john_doe", Email = "john@doecommerce.com", PasswordHash = "$2a$11$DummyHashForDemo", FirstName = "John", LastName = "Doe", PhoneNumber = "+1234567891", Address = "456 Customer Ave, Customer City, CC 67890", Role = UserRole.User, CreatedAt = DateTime.UtcNow, IsActive = true },
            new { Id = 3, Username = "jane_smith", Email = "jane@doecommerce.com", PasswordHash = "$2a$11$DummyHashForDemo", FirstName = "Jane", LastName = "Smith", PhoneNumber = "+1234567892", Address = "789 Shopper Blvd, Shopper Town, ST 13579", Role = UserRole.User, CreatedAt = DateTime.UtcNow, IsActive = true }
        );

        // Seed Shopping Carts
        modelBuilder.Entity<ShoppingCart>().HasData(
            new { Id = 1, UserId = 2, CreatedAt = DateTime.UtcNow }, // John's cart
            new { Id = 2, UserId = 3, CreatedAt = DateTime.UtcNow }  // Jane's cart
        );

        // Seed Sample Orders
        modelBuilder.Entity<Order>().HasData(
            new { Id = 1, UserId = 2, ShippingAddress = "456 Customer Ave, Customer City, CC 67890", PaymentMethod = "Credit Card", Status = OrderStatus.Delivered, TotalAmount = 1099.98m, CreatedAt = DateTime.UtcNow.AddDays(-10) },
            new { Id = 2, UserId = 3, ShippingAddress = "789 Shopper Blvd, Shopper Town, ST 13579", PaymentMethod = "PayPal", Status = OrderStatus.Shipped, TotalAmount = 259.96m, CreatedAt = DateTime.UtcNow.AddDays(-3) }
        );

        // Seed Order Items
        modelBuilder.Entity<OrderItem>().HasData(
            new { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 1299.99m, CreatedAt = DateTime.UtcNow },
            new { Id = 2, OrderId = 1, ProductId = 7, Quantity = 2, UnitPrice = 129.99m, CreatedAt = DateTime.UtcNow },
            new { Id = 3, OrderId = 2, ProductId = 16, Quantity = 1, UnitPrice = 34.99m, CreatedAt = DateTime.UtcNow },
            new { Id = 4, OrderId = 2, ProductId = 12, Quantity = 3, UnitPrice = 29.99m, CreatedAt = DateTime.UtcNow },
            new { Id = 5, OrderId = 2, ProductId = 20, Quantity = 5, UnitPrice = 12.99m, CreatedAt = DateTime.UtcNow }
        );
    }
}
