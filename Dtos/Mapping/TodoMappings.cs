using TodoAPI.Models;

namespace TodoApi.Dtos.Mapping;

public static class TodoMappings
{
    public static ReadTodoDto ToReadDto(this Todo todo) => new(
        Id: todo.Id,
        Title: todo.Title,
        Description: todo.Description,
        IsComplete: todo.IsComplete,
        DueDate: todo.DueDate,
        Priority: todo.Priority,
        CreatedAt: todo.CreatedAt,
        UpdatedAt: todo.UpdatedAt
    );
}