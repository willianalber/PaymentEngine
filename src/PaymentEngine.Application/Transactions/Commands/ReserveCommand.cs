using MediatR;
using PaymentEngine.Application.Common.Models;

namespace PaymentEngine.Application.Transactions.Commands;

public class ReserveCommand : IRequest<Result<Guid>>
{
    public Guid AccountId { get; set; }
    public string ReferenceId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Description { get; set; }
}

