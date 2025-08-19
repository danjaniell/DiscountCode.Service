using DiscountCodeService.Api.Services;
using DiscountCodeService.Api.Tests.Shared;
using DiscountCodeService.Core.DTOs;
using DiscountCodeService.Core.Enums;
using DiscountCodeService.Core.Interfaces;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using Moq;
using Shouldly;

namespace DiscountCodeService.Api.Tests.UnitTests.Services;

public class DiscountCodeGrpcServiceTests
{
    private readonly Mock<IDiscountCodeService> _mockDiscountCodeService;
    private readonly Mock<ILogger<DiscountCodeGrpcService>> _mockLogger;
    private readonly DiscountCodeGrpcService _grpcService;

    public DiscountCodeGrpcServiceTests()
    {
        _mockDiscountCodeService = new Mock<IDiscountCodeService>();
        _mockLogger = new Mock<ILogger<DiscountCodeGrpcService>>();
        _grpcService = new DiscountCodeGrpcService(_mockDiscountCodeService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GenerateCodes_WhenServiceReturnsSuccess_ThenShouldReturnSuccessResponse()
    {
        // Arrange
        var request = TestDataGenerator.SmallGenerateRequest();
        var serviceResult = new GenerateCodesResult(true, ["CODE001", "CODE002"]);

        _mockDiscountCodeService
            .Setup(s => s.GenerateCodesAsync(It.IsAny<GenerateCodesRequest>()))
            .ReturnsAsync(serviceResult);

        // Act
        var response = await _grpcService.GenerateCodes(request, Mock.Of<ServerCallContext>());

        // Assert
        response.Result.ShouldBeTrue();
        response.Codes.Count.ShouldBe(2);
        response.Codes.ShouldContain("CODE001");
        response.Codes.ShouldContain("CODE002");
        response.ErrorMessage.ShouldBeEmpty();
    }

    [Fact]
    public async Task GenerateCodes_WhenServiceReturnsFailure_ThenShouldReturnFailureResponse()
    {
        // Arrange
        var request = TestDataGenerator.InvalidCountRequest();
        var serviceResult = new GenerateCodesResult(false, [], "Validation failed");

        _mockDiscountCodeService
            .Setup(s => s.GenerateCodesAsync(It.IsAny<GenerateCodesRequest>()))
            .ReturnsAsync(serviceResult);

        // Act
        var response = await _grpcService.GenerateCodes(request, Mock.Of<ServerCallContext>());

        // Assert
        response.Result.ShouldBeFalse();
        response.Codes.ShouldBeEmpty();
        response.ErrorMessage.ShouldBe("Validation failed");
    }

    [Fact]
    public async Task UseCode_WhenServiceReturnsSuccess_ThenShouldReturnSuccessResponse()
    {
        // Arrange
        var request = TestDataGenerator.ValidUseCodeRequest();

        _mockDiscountCodeService
            .Setup(s => s.UseCodeAsync(It.IsAny<Core.DTOs.UseCodeRequest>()))
            .ReturnsAsync((UseCodeResult.Success, null));

        // Act
        var response = await _grpcService.UseCode(request, Mock.Of<ServerCallContext>());

        // Assert
        response.Result.ShouldBe(0u);
        response.ErrorMessage.ShouldBeEmpty();
    }

    [Fact]
    public async Task UseCode_WhenServiceReturnsNotFound_ThenShouldReturnNotFoundResponse()
    {
        // Arrange
        var request = TestDataGenerator.ValidUseCodeRequest();

        _mockDiscountCodeService
            .Setup(s => s.UseCodeAsync(It.IsAny<Core.DTOs.UseCodeRequest>()))
            .ReturnsAsync((UseCodeResult.CodeNotFound, "Code not found"));

        // Act
        var response = await _grpcService.UseCode(request, Mock.Of<ServerCallContext>());

        // Assert
        response.Result.ShouldBe(1u);
        response.ErrorMessage.ShouldBe("Code not found");
    }
}