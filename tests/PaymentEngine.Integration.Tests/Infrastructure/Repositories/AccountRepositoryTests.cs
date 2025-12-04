using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using PaymentEngine.Domain.Entities;
using PaymentEngine.Infrastructure.Persistence;
using PaymentEngine.Infrastructure.Repositories;
using Xunit;

namespace PaymentEngine.Integration.Tests.Infrastructure.Repositories;

public class AccountRepositoryTests : IDisposable
{
    private readonly PaymentEngineDbContext _context;
    private readonly AccountRepository _repository;

    public AccountRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<PaymentEngineDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new PaymentEngineDbContext(options);
        _repository = new AccountRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddAccountToDatabase()
    {
        // Arrange
        var account = new Account(Guid.NewGuid(), Guid.NewGuid(), 1000m);

        // Act
        await _repository.AddAsync(account);
        await _context.SaveChangesAsync();

        // Assert
        var savedAccount = await _repository.GetByIdAsync(account.Id);
        savedAccount.Should().NotBeNull();
        savedAccount!.Id.Should().Be(account.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenAccountExists_ShouldReturnAccount()
    {
        // Arrange
        var account = new Account(Guid.NewGuid(), Guid.NewGuid(), 1000m);
        await _repository.AddAsync(account);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(account.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(account.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenAccountDoesNotExist_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

