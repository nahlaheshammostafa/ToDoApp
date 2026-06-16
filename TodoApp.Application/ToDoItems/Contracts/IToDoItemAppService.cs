using TodoApp.Application.ToDoItems.Dtos;

namespace TodoApp.Application.ToDoItems.Contracts
{
    public interface IToDoItemAppService
    {
        Task<List<ToDoItemDto>> GetAllAsync();
        Task<ToDoItemDto> GetByIdAsync(Guid id);
        Task<ToDoItemDto> CreateAsync(CreateUpdateToDoItemDto value);
        Task<ToDoItemDto> UpdateAsync(CreateUpdateToDoItemDto value,Guid id);
        Task DeleteAsync(Guid id);
    }
}
