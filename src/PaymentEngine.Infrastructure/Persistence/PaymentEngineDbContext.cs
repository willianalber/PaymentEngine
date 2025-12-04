using Microsoft.EntityFrameworkCore;
using PaymentEngine.Domain.Entities;
using System.Reflection;

namespace PaymentEngine.Infrastructure.Persistence;

public class PaymentEngineDbContext : DbContext
{
    public PaymentEngineDbContext(DbContextOptions<PaymentEngineDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts { get; set; } = null!;
    public DbSet<Client> Clients { get; set; } = null!;
    public DbSet<Transaction> Transactions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}

