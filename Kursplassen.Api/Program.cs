// Creating the application builder - use to configure settings and services
var builder = WebApplication.CreateBuilder(args);

// Regostering controllers
builder.Services.AddControllers();
// Adding OpenAI
builder.Services.AddOpenApi();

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