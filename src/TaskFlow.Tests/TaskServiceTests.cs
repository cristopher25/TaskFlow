using TaskFlow.Application.Abstractions;
using TaskFlow.Application.Tasks;
using TaskFlow.Domain.Entities;
using TaskStatus = TaskFlow.Domain.Entities.TaskStatus;
using Xunit;
namespace TaskFlow.Tests;
public class TaskServiceTests
{
    [Fact] public async Task List_is_scoped_to_the_requesting_user() { var repo=new FakeTaskRepository(); var service=new TaskService(repo); var item=await service.CreateAsync(new("Mine",null,TaskStatus.Todo,null),"alice",default); Assert.Equal("alice", item.UserId); Assert.Single(await service.ListAsync("alice",default)); Assert.Empty(await service.ListAsync("bob",default)); }
    [Fact] public async Task Update_cannot_modify_another_users_task() { var repo=new FakeTaskRepository(); var service=new TaskService(repo); var item=await service.CreateAsync(new("Mine",null,TaskStatus.Todo,null),"alice",default); Assert.Null(await service.UpdateAsync(item.Id,new("Changed",null,TaskStatus.Done,null),"bob",default)); Assert.Equal("Mine", item.Title); }
    [Fact] public async Task Delete_returns_false_for_unknown_task() { var service=new TaskService(new FakeTaskRepository()); Assert.False(await service.DeleteAsync(Guid.NewGuid(),"alice",default)); }
    private sealed class FakeTaskRepository : ITaskRepository
    { private readonly List<TaskItem> items=[]; public Task<IReadOnlyList<TaskItem>> ListForUserAsync(string id,CancellationToken ct)=>Task.FromResult<IReadOnlyList<TaskItem>>(items.Where(x=>x.UserId==id).ToArray()); public Task<TaskItem?> FindForUserAsync(Guid id,string user,CancellationToken ct)=>Task.FromResult(items.FirstOrDefault(x=>x.Id==id&&x.UserId==user)); public Task AddAsync(TaskItem t,CancellationToken ct){items.Add(t);return Task.CompletedTask;} public Task SaveChangesAsync(CancellationToken ct)=>Task.CompletedTask; public Task RemoveAsync(TaskItem t,CancellationToken ct){items.Remove(t);return Task.CompletedTask;} }
}
