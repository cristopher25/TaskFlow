using TaskFlow.Domain.Entities;
namespace TaskFlow.Application.Abstractions;
public interface IUserRepository
{
    Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct);
    Task AddAsync(AppUser user, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
