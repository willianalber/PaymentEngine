using MediatR;
using PaymentEngine.Application.Common.Models;

namespace PaymentEngine.Application.Transactions.Commands;

public class ReversalCommand : IRequest<Result<Guid>>
{
    public string ReferenceId { get; set; } = string.Empty;
    public string? Description { get; set; }
}

