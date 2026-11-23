// Creating the application builder - use to configure settings and services

using Kursplassen.Api.Data;
using Kursplassen.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registering controllers
builder.Services.AddControllers();
// Adding OpenAPI
builder.Services.AddOpenApi();
// Adding Course Service
builder.Services.AddScoped<CourseService>();
// Adding Password Service
builder.Services.AddScoped<PasswordService>();

builder.Services.AddDbContext<KursplassenDbContext>(options => 
    options.UseMySQL(builder.Configuration.GetConnectionString("KursplassenDatabase") 
    ?? throw new InvalidOperationException("Connection string missing.")));

// Building the application
var app = builder.Build();

// Development-only OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS Redirection - currently listening on local host 5046
app.UseHttpsRedirection();

// Authorisation
app.UseAuthorization();

// Mapping controllers
app.MapControllers();

// Running the application
app.Run();