using System.Net.Mail;
using TaskFlow.Application.Abstractions;
using TaskFlow.Domain.Entities;
namespace TaskFlow.Application.Auth;
public sealed record RegisterInput(string Email, string DisplayName, string Password);
public sealed record AuthResult(string Token, string Email, string DisplayName);
public sealed class AuthService(IUserRepository users, ICredentialService credentials)
{
    public async Task<AuthResult> RegisterAsync(RegisterInput input, CancellationToken ct)
    {
        var email = input.Email?.Trim().ToLowerInvariant() ?? "";
        if (email.Length > 254 || !MailAddress.TryCreate(email, out var parsed) || parsed.Address != email) throw new ArgumentException("Enter a valid email address.");
        if (string.IsNullOrWhiteSpace(input.DisplayName) || input.DisplayName.Trim().Length > 80) throw new ArgumentException("Name is required and must be at most 80 characters.");
        if (input.Password is null || input.Password.Length < 10 || input.Password.Length > 128 || !input.Password.Any(char.IsLetter) || !input.Password.Any(char.IsDigit)) throw new ArgumentException("Password must be 10-128 characters and include a letter and a number.");
        if (await users.FindByEmailAsync(email, ct) is not null) throw new InvalidOperationException("An account with this email already exists.");
        var user = new AppUser(email, input.DisplayName, credentials.Hash(input.Password)); await users.AddAsync(user, ct); await users.SaveChangesAsync(ct);
        return new(credentials.CreateToken(user.Id, user.Email, user.DisplayName), user.Email, user.DisplayName);
    }
    public async Task<AuthResult?> LoginAsync(string email, string password, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(email?.Trim().ToLowerInvariant() ?? "", ct);
        if (user is null || !credentials.Verify(password ?? "", user.PasswordHash)) return null;
        return new(credentials.CreateToken(user.Id, user.Email, user.DisplayName), user.Email, user.DisplayName);
    }
}
