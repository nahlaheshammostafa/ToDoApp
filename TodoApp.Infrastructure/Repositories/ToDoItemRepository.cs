using TodoApp.Domain.Entities;
using TodoApp.Domain.Repositories;
using TodoApp.Infrastructure.Context;
using TodoApp.Infrastructure.Repositories.Base;

namespace TodoApp.Infrastructure.Repositories;

public class ToDoItemRepository :Repository<ToDoItem,Guid> ,IToDoItemRepository
{
    public ToDoItemRepository(AppDbContext appDbContext) : base(appDbContext)
    {
    }
}
