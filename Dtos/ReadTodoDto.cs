using TodoAPI.Models;

namespace TodoApi;

public record ReadTodoDto(
    Guid Id,
    string Title,
    string Description,
    bool IsComplete,
    DateTimeOffset? DueDate,
    Priority Priority,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
    );