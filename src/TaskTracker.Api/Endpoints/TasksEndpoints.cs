using FluentValidation;
using TaskTracker.Application.Pagination;
using TaskTracker.Application.Tasks.Commands;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Application.Tasks.Queries;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.Api.Endpoints;

public static class TasksEndpoints
{
    public static IEndpointRouteBuilder MapTasksEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tasks").WithTags("Tasks");

        group.MapPost("/", CreateTask)
            .WithName("CreateTask")
            .WithSummary("Create a new task")
            .Produces<TaskItemDto>(StatusCodes.Status201Created)
            .ProducesValidationProblem();

        group.MapGet("/", GetTasks)
            .WithName("GetTasks")
            .WithSummary("List tasks (paginated, optionally filtered by status)")
            .Produces<PagedResult<TaskItemDto>>();

        group.MapGet("/{id:guid}", GetTaskById)
            .WithName("GetTaskById")
            .WithSummary("Get a task by id")
            .Produces<TaskItemDto>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPut("/{id:guid}", UpdateTask)
            .WithName("UpdateTask")
            .WithSummary("Update an existing task")
            .Produces<TaskItemDto>()
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity);

        group.MapDelete("/{id:guid}", DeleteTask)
            .WithName("DeleteTask")
            .WithSummary("Delete a task")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> CreateTask(
        CreateTaskRequest request,
        IValidator<CreateTaskRequest> validator,
        CreateTaskHandler handler,
        CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid) return validation.FluentValidationProblem();

        var result = await handler.HandleAsync(request, ct);
        return result.ToHttpResult(dto => Results.Created($"/tasks/{dto.Id}", dto));
    }

    private static async Task<IResult> GetTasks(
        GetTasksHandler handler,
        TaskItemStatus? status,
        int? page,
        int? pageSize,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(
            status,
            new PageRequest(page ?? 1, pageSize ?? 20),
            ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetTaskById(
        Guid id,
        GetTaskByIdHandler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(id, ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> UpdateTask(
        Guid id,
        UpdateTaskRequest request,
        IValidator<UpdateTaskRequest> validator,
        UpdateTaskHandler handler,
        CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid) return validation.FluentValidationProblem();

        var result = await handler.HandleAsync(id, request, ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> DeleteTask(
        Guid id,
        DeleteTaskHandler handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(id, ct);
        return result.ToHttpResult();
    }
}
