using Kursplassen.Api.Services;
using Microsoft.EntityFrameworkCore;
using Kursplassen.Api.Models;

namespace Kursplassen.Api.Data;

public class DevelopmentDataSeeder
{
    private readonly KursplassenDbContext _context;
    private readonly PasswordService _passwordService;

    public DevelopmentDataSeeder(KursplassenDbContext context,  PasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    public async Task SeedAsync()
    {
        bool idaExists = await _context.Users
            .AnyAsync(u => u.Email == "ida@example.com");
        
        if (idaExists == false)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "ida@example.com",
                DisplayName = "Ida Hansen",
                Role = UserRole.Instructor,
                CreatedAtUtc = DateTime.UtcNow,
                PasswordHash = string.Empty
            };
            
            user.PasswordHash = _passwordService.HashPassword(user, "TestPassword123!");
            
            _context.Users.Add(user);
            
            await _context.SaveChangesAsync();
        }
    }
}