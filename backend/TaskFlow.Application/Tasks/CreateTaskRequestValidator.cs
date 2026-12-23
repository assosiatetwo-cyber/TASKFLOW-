using FluentValidation;

namespace TaskFlow.Application.Tasks;

public sealed class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(request => request.Title)
            .NotEmpty()
            .MaximumLength(300);

        RuleFor(request => request.Description)
            .MaximumLength(5000);

        RuleFor(request => request.Position)
            .GreaterThanOrEqualTo(0);
    }
}
