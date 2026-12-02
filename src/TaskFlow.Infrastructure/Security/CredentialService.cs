using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TaskFlow.Application.Abstractions;
namespace TaskFlow.Infrastructure.Security;
public sealed class CredentialService(IConfigurationValues config) : ICredentialService
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
    public bool Verify(string password, string passwordHash) { try { return BCrypt.Net.BCrypt.Verify(password, passwordHash); } catch { return false; } }
    public string CreateToken(string userId, string email, string displayName)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.JwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(config.Issuer, config.Audience, [new(ClaimTypes.NameIdentifier,userId),new(ClaimTypes.Email,email),new(ClaimTypes.Name,displayName)], expires: DateTime.UtcNow.AddHours(8), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
public interface IConfigurationValues { string JwtKey { get; } string Issuer { get; } string Audience { get; } }
