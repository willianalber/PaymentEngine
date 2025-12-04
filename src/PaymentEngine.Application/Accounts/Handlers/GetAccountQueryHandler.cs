using MediatR;
using PaymentEngine.Application.Accounts.Queries;
using PaymentEngine.Application.Common.Models;
using PaymentEngine.Domain.Repositories;

namespace PaymentEngine.Application.Accounts.Handlers;

public class GetAccountQueryHandler : IRequestHandler<GetAccountQuery, Result<AccountDto>>
{
    private readonly IAccountRepository _accountRepository;

    public GetAccountQueryHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<Result<AccountDto>> Handle(GetAccountQuery request, CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByIdAsync(request.AccountId, cancellationToken);

        if (account == null)
            return Result.Failure<AccountDto>("Account not found");

        var dto = new AccountDto
        {
            Id = account.Id,
            ClientId = account.ClientId,
            AvailableBalance = account.AvailableBalance,
            ReservedBalance = account.ReservedBalance,
            CreditLimit = account.CreditLimit,
            CreatedAt = account.CreatedAt,
            UpdatedAt = account.UpdatedAt
        };

        return Result.Success(dto);
    }
}

