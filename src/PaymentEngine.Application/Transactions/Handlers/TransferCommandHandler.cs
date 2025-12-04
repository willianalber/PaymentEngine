using MediatR;
using PaymentEngine.Application.Common.Interfaces;
using PaymentEngine.Application.Common.Models;
using PaymentEngine.Application.Transactions.Commands;
using PaymentEngine.Domain.Repositories;

namespace PaymentEngine.Application.Transactions.Handlers;

public class TransferCommandHandler : IRequestHandler<TransferCommand, Result<Guid>>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IIdempotencyService _idempotencyService;
    private readonly ILockService _lockService;
    private readonly IEventPublisher _eventPublisher;

    public TransferCommandHandler(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        IIdempotencyService idempotencyService,
        ILockService lockService,
        IEventPublisher eventPublisher)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _idempotencyService = idempotencyService;
        _lockService = lockService;
        _eventPublisher = eventPublisher;
    }

    public async Task<Result<Guid>> Handle(TransferCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica completa de transferência
        return Result.Failure<Guid>("Not implemented yet");
    }
}

