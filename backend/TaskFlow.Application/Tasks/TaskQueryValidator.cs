using FluentValidation;

namespace TaskFlow.Application.Tasks;

public sealed class TaskQueryValidator : AbstractValidator<TaskQuery>
{
    public TaskQueryValidator()
    {
        RuleFor(query => query.Page).InclusiveBetween(1, int.MaxValue);
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        RuleFor(query => query.SortBy)
            .Must(value => value is "createdAt" or "updatedAt" or "dueDate" or "title" or "priority" or "status")
            .WithMessage("SortBy must be createdAt, updatedAt, dueDate, title, priority, or status.");
        RuleFor(query => query.SortDirection)
            .Must(value => value is "asc" or "desc")
            .WithMessage("SortDirection must be asc or desc.");
    }
}
