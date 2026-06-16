namespace TodoApp.Application.ToDoItems.Dtos
{
    public class CreateUpdateToDoItemDto
    {
        public string Code { get; set; } = "";
        public string Title { get; set; } = "";
        public bool IsDone { get; set; } = false;
    }
}
