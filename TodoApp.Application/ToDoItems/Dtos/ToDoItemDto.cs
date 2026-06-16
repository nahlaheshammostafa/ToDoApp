using TodoApp.Domain.Shared.Dtos;

namespace TodoApp.Application.ToDoItems.Dtos;

public class ToDoItemDto : BaseDto
{
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public bool IsDone { get; set; } = false;
}
