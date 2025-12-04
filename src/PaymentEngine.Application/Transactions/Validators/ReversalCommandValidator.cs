using FluentValidation;
using PaymentEngine.Application.Transactions.Commands;

namespace PaymentEngine.Application.Transactions.Validators;

public class ReversalCommandValidator : AbstractValidator<ReversalCommand>
{
    public ReversalCommandValidator()
    {
        RuleFor(x => x.ReferenceId)
            .NotEmpty().WithMessage("ReferenceId is required")
            .MaximumLength(100).WithMessage("ReferenceId must not exceed 100 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters");
    }
}

