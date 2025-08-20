using DiscountCodeService.Infrastructure.Tests.Shared;
using Shouldly;

namespace DiscountCodeService.Infrastructure.Tests.IntegrationTests.Repositories;

public class DiscountCodeRepositoryCollisionTests(PostgreSqlTestFixture fixture) : IntegrationTestFactory(fixture)
{
    [Fact]
    public async Task TryInsertCodes_WhenDuplicateCodesExist_ThenShouldInsertOnlyUnique()
    {
        // Arrange
        await using var context = await CreateFreshDbContextAsync();
        var repository = CreateRepository(context);

        var initialCodes = TestDataGenerator.GenerateUniqueCodes(3);
        await repository.TryInsertCodes(initialCodes);

        var mixedCodes = new List<string>
        {
            initialCodes[0],
            initialCodes[1],
            "NEWCODE1",
            "NEWCODE2"
        };

        // Act
        var result = await repository.TryInsertCodes(mixedCodes);

        // Assert
        result.Count.ShouldBe(2);
        result.ShouldContain("NEWCODE1");
        result.ShouldContain("NEWCODE2");
        result.ShouldNotContain(initialCodes[0]);
        result.ShouldNotContain(initialCodes[1]);

        var allSavedCodes = context.DiscountCodes.ToList();
        allSavedCodes.Count.ShouldBe(5);
    }

    [Fact]
    public async Task TryInsertCodes_WhenAllCodesAreDuplicates_ThenShouldReturnEmpty()
    {
        // Arrange
        await using var context = await CreateFreshDbContextAsync();
        var repository = CreateRepository(context);

        var initialCodes = TestDataGenerator.GenerateUniqueCodes(3);
        await repository.TryInsertCodes(initialCodes);

        var duplicateCodes = new List<string>(initialCodes);

        // Act
        var result = await repository.TryInsertCodes(duplicateCodes);

        // Assert
        result.ShouldBeEmpty();

        var allSavedCodes = context.DiscountCodes.ToList();
        allSavedCodes.Count.ShouldBe(3);
    }

    [Fact]
    public async Task TryInsertCodes_WhenConcurrentInserts_ThenShouldHandleCollisions()
    {
        // Arrange
        await using var context1 = await CreateFreshDbContextAsync();
        await using var context2 = Fixture.CreateDbContext();
        var repository1 = CreateRepository(context1);
        var repository2 = CreateRepository(context2);

        var codes1 = new List<string> { "SHARED01", "SHARED02", "UNIQUE01" };
        var codes2 = new List<string> { "SHARED01", "SHARED02", "UNIQUE02" };

        // Act
        var task1 = repository1.TryInsertCodes(codes1);
        var task2 = repository2.TryInsertCodes(codes2);

        var results = await Task.WhenAll(task1, task2);

        // Assert
        var result1 = results[0];
        var result2 = results[1];

        var allInsertedCodes = result1.Concat(result2).ToList();
        allInsertedCodes.Count.ShouldBe(4);
        allInsertedCodes.Distinct().Count().ShouldBe(4);

        var dbCodes = context1.DiscountCodes.Select(c => c.Code).ToList();
        dbCodes.Count.ShouldBe(4);
        dbCodes.ShouldContain("SHARED01");
        dbCodes.ShouldContain("SHARED02");
        dbCodes.ShouldContain("UNIQUE01");
        dbCodes.ShouldContain("UNIQUE02");
    }
}