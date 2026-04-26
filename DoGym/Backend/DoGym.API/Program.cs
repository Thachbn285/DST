using DoGym.API.Controllers;
using DoGym.API.Services;
using DoGym.API.Middleware;
using DoGym.Application.Interfaces;
using DoGym.Domain.Interfaces;
using DoGym.Domain.Services;
using DoGym.Infrastructure.Data;
using DoGym.Infrastructure.Repositories;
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

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Entity Framework
builder.Services.AddDbContext<DoGymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure Shared Auth DbContext
builder.Services.AddDbContext<SharedAuthDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register repositories
builder.Services.AddScoped<IMemberRepository, EfMemberRepository>();
builder.Services.AddScoped<ITrainerRepository, EfTrainerRepository>();
builder.Services.AddScoped<IGymClassRepository, EfGymClassRepository>();
builder.Services.AddScoped<IEquipmentRepository, EfEquipmentRepository>();
builder.Services.AddScoped<IClassBookingRepository, EfClassBookingRepository>();
builder.Services.AddScoped<IPaymentRepository, EfPaymentRepository>();
builder.Services.AddScoped<IPersonalTrainingSessionRepository, EfPersonalTrainingSessionRepository>();
builder.Services.AddScoped<IWorkoutLogRepository, EfWorkoutLogRepository>();

// Register MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DoGym.Application.Handlers.MemberCommandHandlers).Assembly));

// Register domain services
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<IGymClassService, GymClassService>();
builder.Services.AddScoped<IEquipmentService, EquipmentService>();

// Register Shared Auth services
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<Shared.Auth.Domain.Interfaces.IUserRepository, Shared.Auth.Infrastructure.Repositories.EfUserRepository>();
builder.Services.AddScoped<Shared.Auth.Domain.Interfaces.IRoleRepository, Shared.Auth.Infrastructure.Repositories.EfRoleRepository>();
builder.Services.AddScoped<Shared.Auth.Domain.Interfaces.IPermissionRepository, Shared.Auth.Infrastructure.Repositories.EfPermissionRepository>();
builder.Services.AddScoped<IAuthService, Shared.Auth.Services.AuthService>();

// Register password hasher
builder.Services.AddScoped<IPasswordHasher<Shared.Auth.Domain.Entities.User>, PasswordHasher<Shared.Auth.Domain.Entities.User>>();

// Register Redis services
builder.Services.AddSingleton<IConnectionMultiplexer>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("Redis") ?? "localhost:6379";
    return ConnectionMultiplexer.Connect(connectionString);
});
builder.Services.AddScoped<IRedisService, RedisService>();

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new ArgumentNullException("JwtSettings:SecretKey");
var issuer = jwtSettings["Issuer"] ?? "DoGymAPI";
var audience = jwtSettings["Audience"] ?? "DoGymClient";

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

// Register rate limiting
builder.Services.Configure<RateLimitingOptions>(options =>
{
    options.RequestsPerWindow = 100;
    options.WindowSize = TimeSpan.FromMinutes(1);
});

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
app.UseMiddleware<JwtMiddleware>();
app.UseMiddleware<JwtValidationMiddleware>();
app.UseMiddleware<AuthorizationMiddleware>();
app.UseMiddleware<PermissionBasedAuthorizationMiddleware>();

// Use authentication middleware
app.UseAuthentication();
app.UseAuthorization();

app.UseCors("AllowAll");

app.MapControllers();

app.Run();
