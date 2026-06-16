using AutoMapper;
using TodoApp.Application.ToDoItems.Dtos;
using TodoApp.Domain.Entities;

namespace TodoApp.Application.ToDoItems.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ToDoItem, ToDoItemDto>().ReverseMap();
            CreateMap<ToDoItem, CreateUpdateToDoItemDto>().ReverseMap();
            CreateMap<ToDoItemDto, CreateUpdateToDoItemDto>().ReverseMap();
        }
    }
}
