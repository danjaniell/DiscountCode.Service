using DiscountCodeService.Core.Services;
using Shouldly;

namespace DiscountCodeService.Infrastructure.Tests.UnitTests.Services;

public class RandomCodeGeneratorTests
{
    private readonly RandomCodeGenerator _generator = new();

    [Fact]
    public void Generate_WhenLength8_ThenShouldReturn8Characters()
    {
        // Act
        var result = _generator.Generate(8);

        // Assert
        result.Length.ShouldBe(8);
        result.ShouldMatch(@"^[A-Z0-9]+$");
    }

    [Fact]
    public void Generate_WhenLength7_ThenShouldReturn7Characters()
    {
        // Act
        var result = _generator.Generate(7);

        // Assert
        result.Length.ShouldBe(7);
        result.ShouldMatch(@"^[A-Z0-9]+$");
    }

    [Fact]
    public void Generate_WhenCalledMultipleTimes_ThenShouldReturnUniqueCodes()
    {
        // Act
        var codes = Enumerable.Range(0, 100)
            .Select(_ => _generator.Generate(8))
            .ToList();

        // Assert
        codes.Count.ShouldBe(100);
        codes.Distinct().Count().ShouldBe(100);
    }

    [Fact]
    public void GenerateBatch_WhenCount10_ThenShouldReturn10Codes()
    {
        // Act
        var result = _generator.GenerateBatch(10, 8);

        // Assert
        result.Count.ShouldBe(10);
        result.All(code => code.Length == 8).ShouldBeTrue();
        result.All(code => code.All(char.IsLetterOrDigit)).ShouldBeTrue();
    }

    [Fact]
    public void GenerateBatch_WhenCount0_ThenShouldReturnEmptyList()
    {
        // Act
        var result = _generator.GenerateBatch(0, 8);

        // Assert
        result.ShouldBeEmpty();
    }

    [Fact]
    public void GenerateBatch_WhenCalled_ThenShouldReturnUniqueCodesInBatch()
    {
        // Act
        var result = _generator.GenerateBatch(50, 8);

        // Assert
        result.Count.ShouldBe(50);
        result.Distinct().Count().ShouldBe(50);
    }
}