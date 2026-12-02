using TaskFlow.Application.Abstractions;
using TaskFlow.Domain.Entities;
using TaskStatus = TaskFlow.Domain.Entities.TaskStatus;
namespace TaskFlow.Application.Tasks;

public sealed record TaskInput(string Title, string? Description, TaskStatus Status, DateTimeOffset? DueDate);
public sealed class TaskService(ITaskRepository repository)
{
    public Task<IReadOnlyList<TaskItem>> ListAsync(string userId, CancellationToken ct) => repository.ListForUserAsync(userId, ct);
    public Task<TaskItem?> GetAsync(Guid id, string userId, CancellationToken ct) => repository.FindForUserAsync(id, userId, ct);
    public async Task<TaskItem> CreateAsync(TaskInput input, string userId, CancellationToken ct)
    { var item = new TaskItem(input.Title, input.Description ?? "", input.Status, input.DueDate, userId); await repository.AddAsync(item, ct); await repository.SaveChangesAsync(ct); return item; }
    public async Task<TaskItem?> UpdateAsync(Guid id, TaskInput input, string userId, CancellationToken ct)
    { var item = await repository.FindForUserAsync(id, userId, ct); if (item is null) return null; item.Update(input.Title, input.Description ?? "", input.Status, input.DueDate); await repository.SaveChangesAsync(ct); return item; }
    public async Task<bool> DeleteAsync(Guid id, string userId, CancellationToken ct)
    { var item = await repository.FindForUserAsync(id, userId, ct); if (item is null) return false; await repository.RemoveAsync(item, ct); await repository.SaveChangesAsync(ct); return true; }
}
