using MediatR;
using PaymentEngine.Application.Common.Models;

namespace PaymentEngine.Application.Accounts.Queries;

public class GetAccountQuery : IRequest<Result<AccountDto>>
{
    public Guid AccountId { get; set; }
}

public class AccountDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public decimal AvailableBalance { get; set; }
    public decimal ReservedBalance { get; set; }
    public decimal CreditLimit { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

