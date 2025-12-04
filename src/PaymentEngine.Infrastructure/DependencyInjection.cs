using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PaymentEngine.Application.Common.Interfaces;
using PaymentEngine.Domain.Repositories;
using PaymentEngine.Infrastructure.Persistence;
using PaymentEngine.Infrastructure.Repositories;
using PaymentEngine.Infrastructure.Services;

namespace PaymentEngine.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<PaymentEngineDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(PaymentEngineDbContext).Assembly.FullName);
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
            }));

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IIdempotencyService, IdempotencyService>();
        services.AddScoped<ILockService, LockService>();
        services.AddScoped<IEventPublisher, EventPublisher>();

        return services;
    }
}

