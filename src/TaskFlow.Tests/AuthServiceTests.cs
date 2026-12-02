using TaskFlow.Application.Abstractions;
using TaskFlow.Application.Auth;
using TaskFlow.Domain.Entities;
using Xunit;
namespace TaskFlow.Tests;

public sealed class AuthServiceTests
{
    [Fact] public async Task Register_normalizes_email_hashes_password_and_returns_token()
    {
        var users = new FakeUsers(); var passwords = new FakeCredentials(); var service = new AuthService(users, passwords);
        var result = await service.RegisterAsync(new("ALICE@example.com", "Alice", "StrongPass123"), default);
        Assert.Equal("alice@example.com", result.Email); Assert.Equal("hashed:StrongPass123", users.User!.PasswordHash); Assert.Equal("jwt", result.Token);
    }
    [Fact] public async Task Register_rejects_a_weak_password()
    {
        var service = new AuthService(new FakeUsers(), new FakeCredentials());
        await Assert.ThrowsAsync<ArgumentException>(() => service.RegisterAsync(new("alice@example.com", "Alice", "short"), default));
    }
    [Fact] public async Task Login_returns_null_for_an_invalid_password()
    {
        var users = new FakeUsers(); users.User = new AppUser("alice@example.com", "Alice", "hashed:correct123");
        Assert.Null(await new AuthService(users, new FakeCredentials()).LoginAsync("alice@example.com", "wrong123", default));
    }
    private sealed class FakeUsers : IUserRepository
    {
        public AppUser? User { get; set; }
        public Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct) => Task.FromResult(User?.Email == email ? User : null);
        public Task AddAsync(AppUser user, CancellationToken ct) { User = user; return Task.CompletedTask; }
        public Task SaveChangesAsync(CancellationToken ct) => Task.CompletedTask;
    }
    private sealed class FakeCredentials : ICredentialService
    {
        public string Hash(string password) => $"hashed:{password}";
        public bool Verify(string password, string passwordHash) => passwordHash == $"hashed:{password}";
        public string CreateToken(string userId, string email, string displayName) => "jwt";
    }
}
