using MediatR;
using PaymentEngine.Application.Common.Models;

namespace PaymentEngine.Application.Transactions.Commands;

public class TransferCommand : IRequest<Result<Guid>>
{
    public Guid SourceAccountId { get; set; }
    public Guid DestinationAccountId { get; set; }
    public string ReferenceId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}

