using DiscountCodeService.Core.Tests.Shared;
using DiscountCodeService.Core.Validators;
using Shouldly;

namespace DiscountCodeService.Core.Tests.UnitTests.Validators;

public class UseCodeRequestValidatorTests
{
    private readonly UseCodeRequestValidator _validator = new();

    [Fact]
    public void Validate_WhenValid8CharCode_ThenShouldPass()
    {
        // Arrange
        var request = TestDataGenerator.ValidUseCodeRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
        result.Errors.ShouldBeEmpty();
    }

    [Fact]
    public void Validate_WhenValid7CharCode_ThenShouldPass()
    {
        // Arrange
        var request = TestDataGenerator.Valid7CharCodeRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_WhenCodeIsEmpty_ThenShouldFail()
    {
        // Arrange
        var request = TestDataGenerator.EmptyCodeRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "Code");
    }

    [Fact]
    public void Validate_WhenCodeTooShort_ThenShouldFail()
    {
        // Arrange
        var request = TestDataGenerator.TooShortCodeRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "Code");
    }

    [Fact]
    public void Validate_WhenCodeTooLong_ThenShouldFail()
    {
        // Arrange
        var request = TestDataGenerator.TooLongCodeRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "Code");
    }

    [Fact]
    public void Validate_WhenCodeHasInvalidCharacters_ThenShouldFail()
    {
        // Arrange
        var request = TestDataGenerator.InvalidCharacterCodeRequest();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(e => e.PropertyName == "Code");
    }
}