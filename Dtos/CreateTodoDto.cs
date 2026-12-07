using System.ComponentModel.DataAnnotations;
using TodoAPI.Models;

namespace TodoApi.Dtos;

public record CreateTodoDto(
    string Title,
    [Required][StringLength(200)]string Description,
    bool IsComplete,
    DateTimeOffset? DueDate,
    Priority Priority,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
    