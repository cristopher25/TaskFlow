namespace TaskFlow.Domain.Entities;

public sealed class AppUser
{
    public string Id { get; private set; } = Guid.NewGuid().ToString("N");
    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    private AppUser() { }
    public AppUser(string email, string displayName, string passwordHash)
    { Email = email.Trim().ToLowerInvariant(); DisplayName = displayName.Trim(); PasswordHash = passwordHash; }
}
