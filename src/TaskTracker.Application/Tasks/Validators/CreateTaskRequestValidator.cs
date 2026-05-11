using FluentValidation;
using TaskTracker.Application.Tasks.Dtos;
using TaskTracker.Domain.Tasks;

namespace TaskTracker.Application.Tasks.Validators;

public sealed class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(TaskItem.TitleMaxLength)
                .WithMessage($"Title cannot exceed {TaskItem.TitleMaxLength} characters.");

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTimeOffset.UtcNow.AddYears(-100))
                .When(x => x.DueDate.HasValue)
                .WithMessage("DueDate is implausibly far in the past.");
    }
}
