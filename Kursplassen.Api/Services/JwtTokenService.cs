using System.Security.Claims;
using Kursplassen.Api.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace Kursplassen.Api.Services;

public class JwtTokenService
{
    private readonly IConfiguration _configuration;
    
    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        List<Claim> claims = new List<Claim>();
        
        claims.Add(new Claim (JwtRegisteredClaimNames.Sub, user.Id.ToString()));
        claims.Add(new Claim(ClaimTypes.Role, user.Role.ToString()));
        
        string jwtKey = _configuration["Jwt:Key"] 
            ?? throw new InvalidOperationException("JWT signing key configuration missing.");
        
        byte[] jwtKeyBytes = Convert.FromBase64String(jwtKey);

        if (jwtKeyBytes.Length != 32)
        {
            throw new InvalidOperationException("JWT signing key must contain 32 bytes.");
        }
        
        SymmetricSecurityKey signingKey = new SymmetricSecurityKey(jwtKeyBytes);
        
        SigningCredentials signingCredentials = new  SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        
        string jwtIssuer = _configuration["Jwt:Issuer"] 
                           ?? throw new  InvalidOperationException("JWT issuer configuration missing.");

        string jwtAudience = _configuration["Jwt:Audience"]
                             ?? throw new InvalidOperationException("JWT audience configuration missing.");

        DateTime expiresAt = DateTime.UtcNow.AddMinutes(60);

        JwtSecurityToken token = new JwtSecurityToken(
            issuer: jwtIssuer, 
            audience: jwtAudience, 
            claims: claims, 
            expires: expiresAt, 
            signingCredentials: signingCredentials);
        
        JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
        return tokenHandler.WriteToken(token);
    }
}