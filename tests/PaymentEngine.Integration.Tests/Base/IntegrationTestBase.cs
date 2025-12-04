using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PaymentEngine.Infrastructure.Persistence;

namespace PaymentEngine.Integration.Tests.Base;

public abstract class IntegrationTestBase : IDisposable
{
    protected PaymentEngineDbContext Context { get; }

    protected IntegrationTestBase()
    {
        var options = new DbContextOptionsBuilder<PaymentEngineDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        Context = new PaymentEngineDbContext(options);
    }

    protected async Task SaveChangesAsync()
    {
        await Context.SaveChangesAsync();
    }

    public void Dispose()
    {
        Context.Dispose();
    }
}

