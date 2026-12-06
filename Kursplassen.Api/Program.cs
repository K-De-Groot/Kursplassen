// Creating the application builder - use to configure settings and services

using Kursplassen.Api.Data;
using Kursplassen.Api.Middleware;
using Kursplassen.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Kursplassen.Api.HealthChecks;
using System.Threading.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

string jwtIssuer = builder.Configuration["Jwt:Issuer"] 
                   ?? throw new InvalidOperationException("JWT issuer configuration missing.");

string jwtAudience = builder.Configuration["Jwt:Audience"] 
                     ?? throw new InvalidOperationException("JWT audience configuration missing.");

string jwtKey = builder.Configuration["Jwt:Key"]
                ?? throw new  InvalidOperationException("JWT signing key configuration missing.");

byte[] jwtKeyBytes = Convert.FromBase64String(jwtKey);

if (jwtKeyBytes.Length != 32)
{
    throw new InvalidOperationException("JWT signing key must contain 32 bytes.");
}

SymmetricSecurityKey signingKey = new SymmetricSecurityKey(jwtKeyBytes);

// Registering controllers
builder.Services.AddControllers();

// Adding rate limiter
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: partition => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

// Registering Health Checks
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database");

// Adding OpenAPI
builder.Services.AddOpenApi();

// Configure JWT authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        RequireExpirationTime = true,
        ClockSkew = TimeSpan.Zero,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = signingKey,
    };
});

// Adding Authorisation
builder.Services.AddAuthorization();

// Adding Course Service
builder.Services.AddScoped<CourseService>();

// Adding Registration Service
builder.Services.AddScoped<RegistrationService>();

// Adding Password Service
builder.Services.AddScoped<PasswordService>();

// Adding Auth Service
builder.Services.AddScoped<AuthService>();

// Adding JwtTokenService
builder.Services.AddScoped<JwtTokenService>();

// Adding Development Data Seeder
builder.Services.AddScoped<DevelopmentDataSeeder>();

builder.Services.AddDbContext<KursplassenDbContext>(options => 
    options.UseMySQL(builder.Configuration.GetConnectionString("KursplassenDatabase") 
    ?? throw new InvalidOperationException("Connection string missing.")));

// Adding exception handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

// Building the application
var app = builder.Build();

// Global exception handling
app.UseExceptionHandler();

// Development-only OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    using var scope = app.Services.CreateScope();

    var seeder = scope.ServiceProvider
        .GetRequiredService<DevelopmentDataSeeder>();

    await seeder.SeedAsync();
}

// HTTPS Redirection - currently listening on local host 5046
app.UseHttpsRedirection();

// Authentication
app.UseAuthentication();

// Authorisation
app.UseAuthorization();

// Rate limiting
app.UseRateLimiter();

// Mapping controllers
app.MapControllers();

// Mapping Health Checks
app.MapHealthChecks("/health");

// Running the application
app.Run();

public partial class Program { }