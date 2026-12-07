using TodoAPI.Models;

namespace TodoApi.Dtos;

public record UpdateTodoDto(
    string Title,
    string Description,
    bool IsComplete,
    DateTimeOffset? DueDate,
    Priority Priority
);