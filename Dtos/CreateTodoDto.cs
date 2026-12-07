using TodoAPI.Models;

namespace TodoApi.Dtos;

public record CreateTodoDto(
    string Title,
    string Description,
    bool IsComplete,
    DateTimeOffset? DueDate,
    Priority Priority,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
    