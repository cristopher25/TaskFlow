using TaskFlow.Domain.Entities;
using TaskStatus = TaskFlow.Domain.Entities.TaskStatus;
using Xunit;
namespace TaskFlow.Tests;
public class DomainTests
{
    [Fact] public void Task_trims_title_and_defaults_description() { var task = new TaskItem("  Write tests ", "", TaskStatus.Todo, null, "user"); Assert.Equal("Write tests", task.Title); }
    [Theory][InlineData("")][InlineData("  ")][InlineData("This title is far too long for the defined task title limit and must be rejected by the domain")]
    public void Task_rejects_invalid_title(string title) => Assert.Throws<ArgumentException>(() => new TaskItem(title, "", TaskStatus.Todo, null, "user"));
    [Fact] public void Task_rejects_oversized_description() => Assert.Throws<ArgumentException>(() => new TaskItem("Title", new string('x', 2001), TaskStatus.Todo, null, "user"));
}
