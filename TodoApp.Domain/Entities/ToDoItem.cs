using TodoApp.Domain.Shared.Entities;

namespace TodoApp.Domain.Entities;

public class ToDoItem : Base
{
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public bool IsDone { get; set; } = false;
}
