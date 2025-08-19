using DiscountCodeService.Core.Entities;
using DiscountCodeService.Core.Enums;
using DiscountCodeService.Infrastructure.Tests.Shared;
using Shouldly;

namespace DiscountCodeService.Infrastructure.Tests.IntegrationTests.Repositories;

public class DiscountCodeRepositoryTests : IntegrationTestFactory
{
    public DiscountCodeRepositoryTests(PostgreSqlTestFixture fixture) : base(fixture)
    {
    }

    [Fact]
    public async Task TryInsertCodes_WhenValidUniqueCodes_ThenShouldInsertAll()
    {
        // Arrange
        await using var context = await CreateFreshDbContextAsync();
        var repository = CreateRepository(context);
        var testCodes = TestDataGenerator.GenerateUniqueCodes(5);

        // Act
        var result = await repository.TryInsertCodes(testCodes);

        // Assert
        result.Count.ShouldBe(5);
        result.ShouldBe(testCodes);

        var savedCodes = context.DiscountCodes.ToList();
        savedCodes.Count.ShouldBe(5);
        savedCodes.Select(c => c.Code).ShouldBe(testCodes);
    }

    [Fact]
    public async Task TryInsertCodes_WhenEmptyList_ThenShouldReturnEmpty()
    {
        // Arrange
        await using var context = await CreateFreshDbContextAsync();
        var repository = CreateRepository(context);

        // Act
        var result = await repository.TryInsertCodes(new List<string>());

        // Assert
        result.ShouldBeEmpty();
        context.DiscountCodes.ShouldBeEmpty();
    }

    [Fact]
    public async Task TryUseCode_WhenValidUnusedCode_ThenShouldMarkAsUsed()
    {
        // Arrange
        await using var context = await CreateFreshDbContextAsync();
        var repository = CreateRepository(context);

        var testCode = "TESTCODE";
        await context.DiscountCodes.AddAsync(new DiscountCode { Code = testCode });
        await context.SaveChangesAsync();

        // Act
        var result = await repository.TryUseCode(testCode);

        // Assert
        result.ResultCode.ShouldBe(UseCodeResult.Success);
        result.ErrorMessage.ShouldBeNull();

        var updatedCode = context.DiscountCodes.First(c => c.Code == testCode);
        updatedCode.IsUsed.ShouldBeTrue();
        updatedCode.UsedAt.ShouldNotBeNull();
        updatedCode.UsedAt.GetValueOrDefault().ShouldBeInRange(
            DateTime.UtcNow.AddSeconds(-5),
            DateTime.UtcNow.AddSeconds(5));
    }

    [Fact]
    public async Task TryUseCode_WhenNonExistentCode_ThenShouldReturnNotFound()
    {
        // Arrange
        await using var context = await CreateFreshDbContextAsync();
        var repository = CreateRepository(context);

        // Act
        var result = await repository.TryUseCode("NONEXISTENT");

        // Assert
        result.ResultCode.ShouldBe(UseCodeResult.CodeNotFound);
        result.ErrorMessage.ShouldBe("Code not found");
    }

    [Fact]
    public async Task TryUseCode_WhenAlreadyUsedCode_ThenShouldReturnAlreadyUsed()
    {
        // Arrange
        await using var context = await CreateFreshDbContextAsync();
        var repository = CreateRepository(context);

        var testCode = "USEDCODE";
        await context.DiscountCodes.AddAsync(new DiscountCode
        {
            Code = testCode,
            IsUsed = true,
            UsedAt = DateTime.UtcNow.AddHours(-1)
        });
        await context.SaveChangesAsync();

        // Act
        var result = await repository.TryUseCode(testCode);

        // Assert
        result.ResultCode.ShouldBe(UseCodeResult.CodeAlreadyUsed);
        result.ErrorMessage.ShouldBe("Code already used");
    }
}