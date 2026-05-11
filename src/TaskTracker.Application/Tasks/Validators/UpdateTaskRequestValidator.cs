using FluentValidation;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.Application.Tasks.Validators;

public sealed class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(TaskItem.TitleMaxLength)
                .WithMessage($"Title cannot exceed {TaskItem.TitleMaxLength} characters.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Status must be Todo, InProgress or Done.");
    }
}
