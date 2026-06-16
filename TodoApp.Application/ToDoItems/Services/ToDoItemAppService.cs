using AutoMapper;
using System.Linq.Expressions;
using TodoApp.Application.ToDoItems.Contracts;
using TodoApp.Application.ToDoItems.Dtos;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Repositories;
namespace TodoApp.Application.ToDoItems.Services;

public class ToDoItemAppService : IToDoItemAppService
{
    private readonly IToDoItemRepository _repository;
    private readonly IMapper _mapper;
    public ToDoItemAppService(IToDoItemRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ToDoItemDto> CreateAsync(CreateUpdateToDoItemDto value)
    {
        var item = _mapper.Map<ToDoItem>(value);
        if(await _repository.InsertAsync(item))
        {
            return _mapper.Map<ToDoItemDto>(item);
        }
        else
        {
            throw new Exception("Failed to create ToDoItem");
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        try
        {
            await _repository.DeleteAsync(id);
        }
        catch (Exception)
        {
            throw new Exception("Failed to Delete ToDoItem");
        }
    }
    public async Task<List<ToDoItemDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        if (items == null)
        {
            throw new Exception("Failed to Get ToDoItems");

        }
        else
        {
            var dtos = _mapper.Map<List<ToDoItemDto>>(items);
            return dtos;
        }
    }
    public async Task<ToDoItemDto> GetByIdAsync(Guid id)
    {
        var item = await _repository.GetByIdAsync(id);
        if(item == null)
        {
            throw new Exception("Failed to Get ToDoItem");
        }
        else
        {
            var dto = _mapper.Map<ToDoItemDto>(item);
            return dto;
        }
    }

    public async Task<ToDoItemDto> UpdateAsync(CreateUpdateToDoItemDto value, Guid id)
    {
        var item = await _repository.GetByIdAsync(id);
        if(item == null)
        {
            throw new Exception("Failed to Get ToDoItem");
        }
        _mapper.Map(value, item);
        try
        {
             await _repository.UpdateAsync(item);
             var dto = _mapper.Map<ToDoItemDto>(item);
             return dto;
        }
        catch (Exception)
        {
            throw new Exception("Failed to Update ToDoItem");
        }
    }

}
