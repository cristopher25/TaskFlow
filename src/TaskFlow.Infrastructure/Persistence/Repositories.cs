using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Abstractions;
using TaskFlow.Domain.Entities;
namespace TaskFlow.Infrastructure.Persistence;
public sealed class TaskRepository(AppDbContext db) : ITaskRepository
{
    public async Task<IReadOnlyList<TaskItem>> ListForUserAsync(string userId, CancellationToken ct) => await db.Tasks.AsNoTracking().Where(x => x.UserId == userId).OrderBy(x => x.DueDate).ThenByDescending(x => x.CreatedAt).ToListAsync(ct);
    public Task<TaskItem?> FindForUserAsync(Guid id, string userId, CancellationToken ct) => db.Tasks.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct);
    public async Task AddAsync(TaskItem item, CancellationToken ct) => await db.Tasks.AddAsync(item, ct);
    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
    public Task RemoveAsync(TaskItem item, CancellationToken ct) { db.Tasks.Remove(item); return Task.CompletedTask; }
}
public sealed class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct) => db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
    public async Task AddAsync(AppUser user, CancellationToken ct) => await db.Users.AddAsync(user, ct);
    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
