using TaskFlow.Domain.Entities;
namespace TaskFlow.Application.Abstractions;
public interface ITaskRepository
{
    Task<IReadOnlyList<TaskItem>> ListForUserAsync(string userId, CancellationToken ct);
    Task<TaskItem?> FindForUserAsync(Guid id, string userId, CancellationToken ct);
    Task AddAsync(TaskItem item, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
    Task RemoveAsync(TaskItem item, CancellationToken ct);
}
