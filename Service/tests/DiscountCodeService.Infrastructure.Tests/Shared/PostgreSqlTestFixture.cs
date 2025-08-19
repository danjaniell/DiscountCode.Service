using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;
using DiscountCodeService.Infrastructure.Data;

namespace DiscountCodeService.Infrastructure.Tests.Shared;

public class PostgreSqlTestFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgreSqlContainer = new PostgreSqlBuilder()
        .WithDatabase("discountcodes_test")
        .WithUsername("testuser")
        .WithPassword("testpassword")
        .WithCleanUp(true)
        .Build();

    public string ConnectionString => _postgreSqlContainer.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _postgreSqlContainer.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _postgreSqlContainer.StopAsync();
    }

    public DiscountCodeContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DiscountCodeContext>()
            .UseNpgsql(ConnectionString)
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .Options;

        var context = new DiscountCodeContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}