using DiscountCodeService.Core.DTOs;
using DiscountCodeService.Core.Interfaces;
using DiscountCodeService.Core.Services;
using DiscountCodeService.Core.Tests.Shared;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using Moq;
using Shouldly;

namespace DiscountCodeService.Core.Tests.UnitTests.Services;

public class DiscountCodeApplicationServiceTests
{
    private readonly Mock<ICodeGenerator> _mockCodeGenerator;
    private readonly Mock<IDiscountCodeRepository> _mockRepository;
    private readonly Mock<IValidator<GenerateCodesRequest>> _mockGenerateValidator;
    private readonly Mock<IValidator<UseCodeRequest>> _mockUseCodeValidator;
    private readonly Mock<ILogger<DiscountCodeApplicationService>> _mockLogger;
    private readonly DiscountCodeApplicationService _service;

    public DiscountCodeApplicationServiceTests()
    {
        _mockCodeGenerator = new Mock<ICodeGenerator>();
        _mockRepository = new Mock<IDiscountCodeRepository>();
        _mockGenerateValidator = new Mock<IValidator<GenerateCodesRequest>>();
        _mockUseCodeValidator = new Mock<IValidator<UseCodeRequest>>();
        _mockLogger = new Mock<ILogger<DiscountCodeApplicationService>>();

        _service = new DiscountCodeApplicationService(
            _mockCodeGenerator.Object,
            _mockRepository.Object,
            _mockGenerateValidator.Object,
            _mockUseCodeValidator.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task GenerateCodesAsync_WhenValidRequest_ThenShouldReturnSuccess()
    {
        // Arrange
        var request = TestDataGenerator.ValidGenerateRequest();
        var totalCount = (int)request.Count;

        var allGeneratedCodes = new List<string>();
        var batchSize = 100;
        var numBatches = (int)Math.Ceiling((double)totalCount / batchSize);

        for (int i = 0; i < numBatches; i++)
        {
            var batch = Enumerable.Range(1, totalCount)
                                  .Select(n => $"CODE{(allGeneratedCodes.Count + n):D3}")
                                  .ToList();
            allGeneratedCodes.AddRange(batch);
        }

        _mockGenerateValidator
            .Setup(v => v.ValidateAsync(request, default))
            .ReturnsAsync(new ValidationResult());

        var batchIndex = 0;
        _mockCodeGenerator
            .Setup(g => g.GenerateBatch(It.IsAny<int>(), It.IsAny<int>()))
            .Returns(() =>
            {
                var batch = allGeneratedCodes.GetRange(batchIndex * batchSize, totalCount).ToList();
                batchIndex++;
                return batch;
            });

        _mockRepository
            .Setup(r => r.TryInsertCodes(It.IsAny<List<string>>()))
            .ReturnsAsync((List<string> codes) => codes);

        // Act
        var result = await _service.GenerateCodesAsync(request);

        // Assert
        result.Success.ShouldBeTrue();
        result.Codes.Count.ShouldBe(totalCount);
        result.Codes.ShouldBe(allGeneratedCodes);
        result.ErrorMessage.ShouldBeNull();
    }


    [Fact]
    public async Task GenerateCodesAsync_WhenValidationFails_ThenShouldReturnFailure()
    {
        // Arrange
        var request = TestDataGenerator.InvalidCountRequest();
        var validationResult = new ValidationResult(new[]
        {
            new ValidationFailure("Count", "Count must be between 1 and 2000")
        });

        _mockGenerateValidator
            .Setup(v => v.ValidateAsync(request, default))
            .ReturnsAsync(validationResult);

        // Act
        var result = await _service.GenerateCodesAsync(request);

        // Assert
        result.Success.ShouldBeFalse();
        result.Codes.ShouldBeEmpty();
        result.ErrorMessage.ShouldContain("Count must be between 1 and 2000");

        _mockCodeGenerator.Verify(g => g.GenerateBatch(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        _mockRepository.Verify(r => r.TryInsertCodes(It.IsAny<List<string>>()), Times.Never);
    }
}