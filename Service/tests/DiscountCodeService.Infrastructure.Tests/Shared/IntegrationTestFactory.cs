using Microsoft.Extensions.Logging;
using Moq;
using DiscountCodeService.Infrastructure.Data;
using DiscountCodeService.Infrastructure.Repositories;

namespace DiscountCodeService.Infrastructure.Tests.Shared;

public abstract class IntegrationTestFactory(PostgreSqlTestFixture fixture) : IClassFixture<PostgreSqlTestFixture>
{
    protected readonly PostgreSqlTestFixture Fixture = fixture;
    protected readonly Mock<ILogger<DiscountCodeRepository>> MockLogger = new();

    protected DiscountCodeRepository CreateRepository(DiscountCodeContext context)
    {
        return new DiscountCodeRepository(context, MockLogger.Object);
    }

    protected async Task<DiscountCodeContext> CreateFreshDbContextAsync()
    {
        var context = Fixture.CreateDbContext();

        context.DiscountCodes.RemoveRange(context.DiscountCodes);
        await context.SaveChangesAsync();

        return context;
    }
}