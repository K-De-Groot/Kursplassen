using Kursplassen.Api.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;

namespace Kursplassen.Api.HealthChecks;

public class DatabaseHealthCheck : IHealthCheck
{
    private readonly KursplassenDbContext _context;
    
    public DatabaseHealthCheck(KursplassenDbContext context)
    {
        _context = context;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        bool healthy = await _context.Database.CanConnectAsync(cancellationToken);

        if (healthy)
        {
            return HealthCheckResult.Healthy("Database connection successful.");
        }
        else
        {
            return HealthCheckResult.Unhealthy("Database connection failed.");
        }
    }
}