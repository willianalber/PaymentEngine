using FluentValidation;
using PaymentEngine.Application.Transactions.Commands;

namespace PaymentEngine.Application.Transactions.Validators;

public class TransferCommandValidator : AbstractValidator<TransferCommand>
{
    public TransferCommandValidator()
    {
        RuleFor(x => x.SourceAccountId)
            .NotEmpty().WithMessage("SourceAccountId is required")
            .NotEqual(x => x.DestinationAccountId).WithMessage("Source and destination accounts must be different");

        RuleFor(x => x.DestinationAccountId)
            .NotEmpty().WithMessage("DestinationAccountId is required");

        RuleFor(x => x.ReferenceId)
            .NotEmpty().WithMessage("ReferenceId is required")
            .MaximumLength(100).WithMessage("ReferenceId must not exceed 100 characters");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than zero");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters");
    }
}

