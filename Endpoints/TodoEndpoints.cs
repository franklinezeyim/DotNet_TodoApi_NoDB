using TodoApi.Dtos;
using TodoAPI.Models;
using TodoApi.Dtos.Mapping;

namespace TodoApi.Endpoints;

public static class TodoEndpoints
{
    private static readonly List<Todo> todos = new()
    {
        new Todo
        {
            Id = Guid.CreateVersion7(),
            // Id = Guid.NewGuid(),
            Title = "Procurement Moment",
            Description = "Head to the market or store to get items for tomorrow's meeting",
            IsComplete = false,
            DueDate = DateTime.Now.AddDays(7),
            Priority = Priority.Medium,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        },
        new Todo
        {
            Id = Guid.CreateVersion7(),
            Title = "Meeting",
            Description = "Prepare for the meeting",
            IsComplete = false,
            DueDate = DateTime.Now.AddDays(1),
            Priority = Priority.Medium,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        }
        
    };

    public static void MapTodosEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/todos").WithTags("Todos");

        // GET /todos
        group.MapGet("/", async () =>
            {
                // var readDto = todos.Select(todo => new ReadTodoDto(
                //     todo.Id,
                //     todo.Title,
                //     todo.Description,
                //     todo.IsComplete,
                //     todo.DueDate,
                //     todo.Priority,
                //     todo.CreatedAt,
                //     todo.UpdatedAt
                // ));
                return Results.Ok(todos.Select(t => t.ToReadDto()));

            }
        );

        // group.MapGet("/", async () =>
        // {
        //     return Results.Ok(todos);
        // });

        // GET /todos/{id}
        group.MapGet("/{id:guid}", async (Guid id) =>
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);

            // var readDto = new ReadTodoDto(
            //     todo.Id,
            //     todo.Title,
            //     todo.Description,
            //     todo.IsComplete,
            //     todo.DueDate,
            //     todo.Priority,
            //     todo.CreatedAt,
            //     todo.UpdatedAt
            // );

            return todo is not null ? Results.Ok(todo.ToReadDto()) : Results.NotFound();
        }).WithName("GetTodoById");


        // POST /todos
        group.MapPost("/", (CreateTodoDto newTodo) =>
            {
                var todo = new Todo()
                {
                    Id = Guid.CreateVersion7(),
                    Title = newTodo.Title,
                    Description = newTodo.Description,
                    IsComplete = newTodo.IsComplete,
                    DueDate = newTodo.DueDate,
                    Priority = newTodo.Priority,
                    CreatedAt = newTodo.CreatedAt,
                    UpdatedAt = newTodo.UpdatedAt
                };

                todos.Add(todo);

                // ReadTodoDto readDto = new ReadTodoDto(
                //     todo.Id,
                //     todo.Title,
                //     todo.Description,
                //     todo.IsComplete,
                //     todo.DueDate,
                //     todo.Priority,
                //     todo.CreatedAt,
                //     todo.UpdatedAt
                // );

                return Results.CreatedAtRoute("GetTodoById", new { id = todo.Id }, todo.ToReadDto());
            }
        ).WithName("CreateTodo").WithDescription("Create a new todo item");


        // PUT /todos/{id}

        group.MapPut("/{id:guid}", (Guid id, UpdateTodoDto updatedTodo) =>
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return Results.NotFound();

            todo.Title = updatedTodo.Title;
            todo.Description = updatedTodo.Description;
            todo.IsComplete = updatedTodo.IsComplete;
            todo.DueDate = updatedTodo.DueDate;
            todo.Priority = updatedTodo.Priority;
            todo.UpdatedAt = DateTimeOffset.Now;

            return Results.NoContent();
        }).WithName("UpdateTodo").WithDescription("Replace an eisting todo item");

        // PATCH /todos/{id}

        group.MapPatch("/{id:guid}", (Guid id, PatchTodoDto patch) =>
            {
                var todo = todos.FirstOrDefault(t => t.Id == id);
                if (todo == null) return Results.NotFound();

                if (patch.Title is not null) todo.Title = patch.Title;
                if (patch.Description is not null) todo.Description = patch.Description;
                if (patch.IsComplete is not null) todo.IsComplete = patch.IsComplete.Value;
                if (patch.DueDate is not null) todo.DueDate = patch.DueDate.Value;
                if (patch.Priority is not null) todo.Priority = patch.Priority.Value;
                todo.UpdatedAt = DateTimeOffset.Now;

                return Results.Ok(todo.ToReadDto());
            }
        ).WithName("PatchTodo").WithDescription("Partially update a todo item");

        // DELETE /todos/{id}

        group.MapDelete("/{id:guid}", (Guid id) =>
            {
                var removed = todos.RemoveAll(t => t.Id == id);
                return removed == 0 ? Results.NotFound() : Results.NoContent();
            }
        );
    }
}

            
           