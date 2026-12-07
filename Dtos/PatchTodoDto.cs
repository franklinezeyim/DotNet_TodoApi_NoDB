using TodoAPI.Models;

namespace TodoApi.Dtos;
//Every field optional for PATCH
public record PatchTodoDto(
    string? Title,
    string? Description,
    bool? IsComplete,
    DateTimeOffset? DueDate,
    Priority? Priority
);