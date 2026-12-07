// Models/Todo.cs
using System.ComponentModel.DataAnnotations;

namespace TodoAPI.Models
{
    public enum Priority
    {
        Low,
        Medium,
        High
    }
    public class Todo
    {
        [Key]
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsComplete { get; set; }
        public DateTimeOffset? DueDate { get; set; }
        public Priority Priority { get; set; } = Priority.Low;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }

        public Todo()
        {
            IsComplete = false;
        }
    }
}