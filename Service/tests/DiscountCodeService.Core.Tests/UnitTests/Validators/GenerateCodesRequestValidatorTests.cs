using DiscountCodeService.Core.Tests.Shared;
using DiscountCodeService.Core.Validators;
using Shouldly;

namespace DiscountCodeService.Core.Tests.UnitTests.Validators;

public class GenerateCodesRequestValidatorTests
{
    private readonly GenerateCodesRequestValidator _validator = new();

    [Fact]
    public void Validate_WhenValidRequest_ThenShouldPass()
    {
        // Arrange
        var request = TestDataGenerator.ValidGenerateRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
        result.Errors.ShouldBeEmpty();
    }

    [Fact]
    public void Validate_WhenMinimumValidValues_ThenShouldPass()
    {
        // Arrange
        var request = TestDataGenerator.MinimumValidRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_WhenMaximumValidValues_ThenShouldPass()
    {
        // Arrange
        var request = TestDataGenerator.MaximumValidRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_WhenCountIsZero_ThenShouldFail()
    {
        // Arrange
        var request = TestDataGenerator.ZeroCountRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "Count");
    }

    [Fact]
    public void Validate_WhenCountExceedsLimit_ThenShouldFail()
    {
        // Arrange
        var request = TestDataGenerator.InvalidCountRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "Count");
    }

    [Fact]
    public void Validate_WhenLengthBelowMinimum_ThenShouldFail()
    {
        // Arrange
        var request = TestDataGenerator.InvalidLengthRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "Length");
    }
}