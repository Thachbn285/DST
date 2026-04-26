using DoEcommerce.API.Controllers;
using DoEcommerce.API.Services;
using DoEcommerce.API.Middleware;
using DoEcommerce.Application.Interfaces;
using DoEcommerce.Domain.Interfaces;
using DoEcommerce.Infrastructure.Data;
using DoEcommerce.Infrastructure.Repositories;
using DoEcommerce.Infrastructure.Messaging;
using DoEcommerce.Infrastructure.Messaging.RabbitMqHandlers;
using DoEcommerce.Infrastructure.Messaging.KafkaConsumers;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Shared.Auth.Services;
using Shared.Auth.Middleware;
using Shared.Auth.Domain.Interfaces;
using Shared.Auth.Infrastructure.Data;
using StackExchange.Redis;
using IUserRepository = DoEcommerce.Domain.Interfaces.IUserRepository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Entity Framework
builder.Services.AddDbContext<DoEcommerceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Shared Auth DbContext
builder.Services.AddDbContext<SharedAuthDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repositories
builder.Services.AddScoped<IProductRepository, EfProductRepository>();
builder.Services.AddScoped<IUserRepository, EfUserRepository>();
builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<IShoppingCartRepository, EfShoppingCartRepository>();

// Register new repositories for advanced features
builder.Services.AddScoped<IWarehouseRepository, EfWarehouseRepository>();
builder.Services.AddScoped<IInventoryRepository, EfInventoryRepository>();
builder.Services.AddScoped<ISupplierRepository, EfSupplierRepository>();
builder.Services.AddScoped<IPurchaseOrderRepository, EfPurchaseOrderRepository>();
builder.Services.AddScoped<IStockMovementRepository, EfStockMovementRepository>();
builder.Services.AddScoped<ICouponRepository, EfCouponRepository>();
builder.Services.AddScoped<ISearchRepository, EfSearchRepository>();

// Register MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(DoEcommerce.Application.Handlers.ProductCommandHandlers).Assembly));

// Register domain services
builder.Services.AddScoped<IProductService, ProductService>();

// Register Shared Auth services
builder.Services.AddScoped<Shared.Auth.Services.IJwtService, Shared.Auth.Services.JwtService>();
builder.Services
    .AddScoped<Shared.Auth.Domain.Interfaces.IUserRepository,
        Shared.Auth.Infrastructure.Repositories.EfUserRepository>();
builder.Services
    .AddScoped<Shared.Auth.Domain.Interfaces.IRoleRepository,
        Shared.Auth.Infrastructure.Repositories.EfRoleRepository>();
builder.Services
    .AddScoped<Shared.Auth.Domain.Interfaces.IPermissionRepository,
        Shared.Auth.Infrastructure.Repositories.EfPermissionRepository>();
builder.Services.AddScoped<Shared.Auth.Services.IAuthService, Shared.Auth.Services.AuthService>();

// Keep local password hasher for compatibility
builder.Services
    .AddScoped<IPasswordHasher<DoEcommerce.Domain.Entities.User>, PasswordHasher<DoEcommerce.Domain.Entities.User>>();

// Register Redis services
builder.Services.AddSingleton<IConnectionMultiplexer>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("Redis") ?? "localhost:6379";
    return ConnectionMultiplexer.Connect(connectionString);
});
builder.Services.AddScoped<IRedisService, RedisService>();

// Register rate limiting
builder.Services.Configure<RateLimitingOptions>(options =>
{
    options.RequestsPerWindow = 100;
    options.WindowSize = TimeSpan.FromMinutes(1);
});

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new ArgumentNullException("JwtSettings:SecretKey");
var issuer = jwtSettings["Issuer"] ?? "DoEcommerceAPI";
var audience = jwtSettings["Audience"] ?? "DoEcommerceClient";

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

// Register messaging services
builder.Services.AddSingleton<IRabbitMqPublisher, RabbitMqPublisher>();
builder.Services.AddSingleton<IKafkaProducer, KafkaProducer>();

// Register background services for message handling
builder.Services.AddHostedService<EmailNotificationHandler>();
builder.Services.AddHostedService<InventoryUpdateHandler>();
builder.Services.AddHostedService<AnalyticsConsumer>();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Use rate limiting middleware
app.UseMiddleware<RateLimitingMiddleware>();

// Use CSRF middleware
app.UseMiddleware<CsrfMiddleware>();

// Use Shared Auth middleware
app.UseMiddleware<DoEcommerce.API.Middleware.JwtMiddleware>();
app.UseMiddleware<Shared.Auth.Middleware.JwtMiddleware>();
app.UseMiddleware<DoEcommerce.API.Middleware.JwtValidationMiddleware>();
app.UseMiddleware<Shared.Auth.Middleware.AuthorizationMiddleware>();
app.UseMiddleware<Shared.Auth.Middleware.PermissionBasedAuthorizationMiddleware>();

// Use authentication middleware
app.UseAuthentication();
app.UseAuthorization();

app.UseCors("AllowAll");

app.MapControllers();

app.Run();
