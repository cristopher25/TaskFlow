namespace TaskFlow.Domain.Entities;

public enum TaskStatus { Todo, InProgress, Done }

public sealed class TaskItem
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public TaskStatus Status { get; private set; } = TaskStatus.Todo;
    public DateTimeOffset? DueDate { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    private TaskItem() { }
    public TaskItem(string title, string description, TaskStatus status, DateTimeOffset? dueDate, string userId)
    { Update(title, description, status, dueDate); UserId = userId; }
    public void Update(string title, string description, TaskStatus status, DateTimeOffset? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 120) throw new ArgumentException("Title is required and must be at most 120 characters.", nameof(title));
        if (description?.Length > 2000) throw new ArgumentException("Description must be at most 2,000 characters.", nameof(description));
        if (!Enum.IsDefined(status)) throw new ArgumentException("Status is invalid.", nameof(status));
        Title = title.Trim(); Description = description?.Trim() ?? string.Empty; Status = status; DueDate = dueDate;
    }
}
