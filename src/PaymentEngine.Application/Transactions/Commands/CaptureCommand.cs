using MediatR;
using PaymentEngine.Application.Common.Models;

namespace PaymentEngine.Application.Transactions.Commands;

public class CaptureCommand : IRequest<Result<Guid>>
{
    public string ReferenceId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}

