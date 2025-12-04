using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PaymentEngine.Api;
using PaymentEngine.Infrastructure.Persistence;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace PaymentEngine.Integration.Tests.Api;

public class TransactionsControllerTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public TransactionsControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<PaymentEngineDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<PaymentEngineDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDb");
                });
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task Credit_WithValidCommand_ShouldReturnBadRequest_WhenNotImplemented()
    {
        // Arrange
        var command = new
        {
            AccountId = Guid.NewGuid(),
            ReferenceId = "REF-001",
            Amount = 100m,
            Description = "Test credit"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/transactions/credit", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    public void Dispose()
    {
        _client.Dispose();
    }
}

