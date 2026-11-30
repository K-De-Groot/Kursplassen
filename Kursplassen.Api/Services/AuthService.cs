using Kursplassen.Api.Data;
using Kursplassen.Api.Models;
using Kursplassen.Api.DTOs;
using Microsoft.EntityFrameworkCore;
using Kursplassen.Api.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace Kursplassen.Api.Services;

public class AuthService
{
    private readonly KursplassenDbContext _context;

    private readonly PasswordService _passwordService;
    
    private readonly JwtTokenService _jwtTokenService;
    
    public AuthService(KursplassenDbContext context, PasswordService passwordService, JwtTokenService jwtTokenService)
    {
        _context = context;
        _passwordService = passwordService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        string normalisedEmail = request.Email.Trim().ToLowerInvariant();
        
        bool emailExists = await _context.Users
            .AnyAsync(u => u.Email == normalisedEmail);

        if (emailExists)
        {
            throw new EmailAlreadyExistsException("Email is already registered.");
        }

        var user = new User()
        {
            Id = Guid.NewGuid(),
            Email = normalisedEmail,
            DisplayName = request.DisplayName,
            Role = UserRole.Participant,
            CreatedAtUtc = DateTime.UtcNow,
            PasswordHash = string.Empty
        };

        user.PasswordHash = _passwordService.HashPassword(user, request.Password);
            
        _context.Users.Add(user);
            
        await _context.SaveChangesAsync();
    }

    public async Task<string> LoginAsync(LoginRequest request)
    {
        string normalisedEmail = request.Email.Trim().ToLowerInvariant();
        
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == normalisedEmail);

        if (user == null)
        {
            throw new InvalidCredentialsException("Invalid email or password.");
        }

        PasswordVerificationResult passwordValid = _passwordService.VerifyPassword(user, user.PasswordHash, request.Password);

        if (passwordValid == PasswordVerificationResult.Failed)
        {
            throw new InvalidCredentialsException("Invalid email or password.");
        }
        
        return _jwtTokenService.GenerateToken(user);
    }
}