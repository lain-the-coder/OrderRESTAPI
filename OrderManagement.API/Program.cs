using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OrderManagement.API.Middleware;
using OrderManagement.API.Validators;
using OrderManagement.Repository;
using OrderManagement.Services;
using OrderManagement.Services.DTOs;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- Serilog (FIRST — before anything else) ---
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
    .WriteTo.Console(
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}",
        retainedFileCountLimit: 30)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// --- Authentication (JWT Bearer — placeholder, disabled by default via [AllowAnonymous]) ---
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "placeholder-secret-key-replace-in-production-min-32-chars!!";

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
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"] ?? "OrderManagement",
        ValidAudience = jwtSettings["Audience"] ?? "OrderManagement",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

// --- Repository & Services Layers (DI extension methods) ---
builder.Services.AddRepositoryServices(builder.Configuration);
builder.Services.AddServicesLayer();

// --- Validators ---
builder.Services.AddScoped<IValidator<CreateOrderDTO>, CreateOrderDTOValidator>();
builder.Services.AddScoped<IValidator<UpdateOrderDTO>, UpdateOrderDTOValidator>();

// --- Controllers & Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Order Management API", Version = "v1" });
});

var app = builder.Build();

// --- Middleware Pipeline (ORDER MATTERS) ---
app.UseMiddleware<ExceptionHandlingMiddleware>();    // FIRST — wraps everything
app.UseMiddleware<RequestLoggingMiddleware>();       // SECOND — bookends the request

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

/// <summary>
/// Partial class declaration to enable WebApplicationFactory in integration tests.
/// </summary>
public partial class Program { }