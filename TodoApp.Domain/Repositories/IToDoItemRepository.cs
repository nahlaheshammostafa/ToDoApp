using TodoApp.Domain.Entities;
using TodoApp.Domain.Repositories.Base;

namespace TodoApp.Domain.Repositories;

public interface IToDoItemRepository : IRepository<ToDoItem, Guid>
{

}
