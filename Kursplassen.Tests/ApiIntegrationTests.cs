using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Kursplassen.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.TestHost;
using System.Net;

namespace Kursplassen.Tests;

public class ApiIntegrationTests
{
    [Fact]
    public async Task GetMyRegistrations_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var factory = new KursplassenTestFactory();
        
        using var client = factory.CreateClient();
        
        var response = await client.GetAsync("/api/registrations/mine");
        
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}

public class KursplassenTestFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<KursplassenDbContext>();
            services.RemoveAll<DbContextOptions<KursplassenDbContext>>();

            services.AddScoped<KursplassenDbContext>(_ =>
                throw new InvalidOperationException(
                    "Database access is not permitted in this integration test."));
        });
    }
}