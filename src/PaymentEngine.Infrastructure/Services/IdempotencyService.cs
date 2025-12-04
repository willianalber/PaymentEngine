using Microsoft.EntityFrameworkCore;
using PaymentEngine.Application.Common.Interfaces;
using PaymentEngine.Infrastructure.Persistence;

namespace PaymentEngine.Infrastructure.Services;

public class IdempotencyService : IIdempotencyService
{
    private readonly PaymentEngineDbContext _context;

    public IdempotencyService(PaymentEngineDbContext context)
    {
        _context = context;
    }

    public async Task<bool> IsProcessedAsync(string referenceId, CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .AnyAsync(t => t.ReferenceId == referenceId && t.Status != Domain.Entities.TransactionStatus.Pending, cancellationToken);
    }

    public async Task MarkAsProcessedAsync(string referenceId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        // A idempotência é garantida pela existência da transação com o referenceId
        // Este método pode ser usado para logging ou auditoria adicional se necessário
        await Task.CompletedTask;
    }
}

