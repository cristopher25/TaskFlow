namespace TaskFlow.Application.Abstractions;
public interface ICredentialService
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
    string CreateToken(string userId, string email, string displayName);
}
