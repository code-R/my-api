using FluentValidation;

namespace My.Api.Application.UseCases.Clients.Commands.CreateClient;

/// <summary>
/// Validator for CreateClientCommand.
/// </summary>
public class CreateClientCommandValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

        RuleFor(x => x.ClientIdentifier)
            .NotEmpty().WithMessage("Client identifier is required.")
            .MaximumLength(50).WithMessage("Client identifier cannot exceed 50 characters.")
            .Matches("^[a-zA-Z0-9_-]+$").WithMessage("Client identifier can only contain letters, numbers, underscores, and hyphens.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.")
            .When(x => x.Description is not null);
    }
}
