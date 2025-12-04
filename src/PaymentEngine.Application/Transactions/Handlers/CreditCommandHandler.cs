using MediatR;
using PaymentEngine.Application.Common.Interfaces;
using PaymentEngine.Application.Common.Models;
using PaymentEngine.Application.Transactions.Commands;
using PaymentEngine.Domain.Entities;
using PaymentEngine.Domain.Events;
using PaymentEngine.Domain.Repositories;

namespace PaymentEngine.Application.Transactions.Handlers;

public class CreditCommandHandler : IRequestHandler<CreditCommand, Result<Guid>>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IIdempotencyService _idempotencyService;
    private readonly ILockService _lockService;
    private readonly IEventPublisher _eventPublisher;

    public CreditCommandHandler(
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

    public async Task<Result<Guid>> Handle(CreditCommand request, CancellationToken cancellationToken)
    {
        // TODO: Implementar lógica completa de crédito
        // - Verificar idempotência
        // - Adquirir lock
        // - Validar conta
        // - Criar transação
        // - Atualizar saldo
        // - Publicar eventos

        return Result.Failure<Guid>("Not implemented yet");
    }
}

