using Microsoft.EntityFrameworkCore;
using PaymentEngine.Domain.Entities;
using PaymentEngine.Domain.Repositories;
using PaymentEngine.Infrastructure.Persistence;

namespace PaymentEngine.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly PaymentEngineDbContext _context;

    public AccountRepository(PaymentEngineDbContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Accounts
            .Include(a => a.Client)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<Account?> GetByIdWithLockAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Using pessimistic lock with EF Core
        // Note: This requires a transaction to work properly
        // Using raw SQL for pessimistic locking, then loading related entities
        var account = await _context.Accounts
            .FromSqlRaw("SELECT * FROM Accounts WITH (UPDLOCK, ROWLOCK) WHERE Id = {0}", id)
            .FirstOrDefaultAsync(cancellationToken);

        if (account != null)
        {
            await _context.Entry(account)
                .Reference(a => a.Client)
                .LoadAsync(cancellationToken);
        }

        return account;
    }

    public async Task<Account?> GetByClientIdAsync(Guid clientId, CancellationToken cancellationToken = default)
    {
        return await _context.Accounts
            .Include(a => a.Client)
            .FirstOrDefaultAsync(a => a.ClientId == clientId, cancellationToken);
    }

    public async Task<IEnumerable<Account>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Accounts
            .Include(a => a.Client)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        await _context.Accounts.AddAsync(account, cancellationToken);
    }

    public Task UpdateAsync(Account account, CancellationToken cancellationToken = default)
    {
        _context.Accounts.Update(account);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Accounts.AnyAsync(a => a.Id == id, cancellationToken);
    }
}

