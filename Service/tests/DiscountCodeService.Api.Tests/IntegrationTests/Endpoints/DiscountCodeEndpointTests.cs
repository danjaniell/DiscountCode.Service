using Grpc.Net.Client;
using DiscountCodeService.Api.Protos;
using DiscountCodeService.Api.Tests.Shared;
using Shouldly;

namespace DiscountCodeService.Api.Tests.IntegrationTests.Endpoints;

public class DiscountCodeEndpointTests : IClassFixture<GrpcTestFixture>
{
    private readonly GrpcTestFixture _fixture;
    private readonly GrpcChannel _channel;
    private readonly Protos.DiscountCodeService.DiscountCodeServiceClient _client;

    public DiscountCodeEndpointTests(GrpcTestFixture fixture)
    {
        _fixture = fixture;

        var httpClient = fixture.CreateClient();
        _channel = GrpcChannel.ForAddress(httpClient.BaseAddress!, new GrpcChannelOptions
        {
            HttpClient = httpClient
        });

        _client = new Protos.DiscountCodeService.DiscountCodeServiceClient(_channel);
    }

    [Fact]
    public async Task GenerateCodes_WhenValidRequest_ThenShouldReturnCodes()
    {
        // Arrange
        await _fixture.CleanDatabaseAsync();
        var request = TestDataGenerator.SmallGenerateRequest();

        // Act
        var response = await _client.GenerateCodesAsync(request);

        // Assert
        response.Result.ShouldBeTrue();
        response.Codes.Count.ShouldBe((int)request.Count);
        response.Codes.All(code => code.Length == request.Length).ShouldBeTrue();
        response.Codes.All(code => code.All(char.IsLetterOrDigit)).ShouldBeTrue();
        response.ErrorMessage.ShouldBeEmpty();
    }

    [Fact]
    public async Task GenerateCodes_WhenInvalidCount_ThenShouldReturnValidationError()
    {
        // Arrange
        await _fixture.CleanDatabaseAsync();
        var request = TestDataGenerator.InvalidCountRequest();

        // Act
        var response = await _client.GenerateCodesAsync(request);

        // Assert
        response.Result.ShouldBeFalse();
        response.Codes.ShouldBeEmpty();
        response.ErrorMessage.ShouldNotBeEmpty();
    }

    [Fact]
    public async Task UseCode_WhenValidExistingCode_ThenShouldReturnSuccess()
    {
        // Arrange
        await _fixture.CleanDatabaseAsync();

        var generateRequest = new GenerateRequest { Count = 1, Length = 8 };
        var generateResponse = await _client.GenerateCodesAsync(generateRequest);
        var codeToUse = generateResponse.Codes.First();

        var useRequest = new UseCodeRequest { Code = codeToUse };

        // Act
        var response = await _client.UseCodeAsync(useRequest);

        // Assert
        response.Result.ShouldBe(0u); // Success
        response.ErrorMessage.ShouldBeEmpty();
    }

    [Fact]
    public async Task UseCode_WhenNonExistentCode_ThenShouldReturnNotFound()
    {
        // Arrange
        await _fixture.CleanDatabaseAsync();
        var request = new UseCodeRequest { Code = "NOTFOUND" };

        // Act
        var response = await _client.UseCodeAsync(request);

        // Assert
        response.Result.ShouldBe(1u); // CodeNotFound
        response.ErrorMessage.ShouldBe("Code not found");
    }

    [Fact]
    public async Task GenerateAndUseCodes_WhenEndToEndWorkflow_ThenShouldWorkCorrectly()
    {
        // Arrange
        await _fixture.CleanDatabaseAsync();

        // Act 1: Generate codes
        var generateRequest = new GenerateRequest { Count = 3, Length = 8 };
        var generateResponse = await _client.GenerateCodesAsync(generateRequest);

        //Generate
        generateResponse.Result.ShouldBeTrue();
        generateResponse.Codes.Count.ShouldBe(3);

        //Use Code
        var firstCode = generateResponse.Codes.First();
        var useRequest = new UseCodeRequest { Code = firstCode };
        var useResponse = await _client.UseCodeAsync(useRequest);

        //Usage successful
        useResponse.Result.ShouldBe(0u);

        //Try to use same code again
        var useAgainResponse = await _client.UseCodeAsync(useRequest);

        //Should fail as already used
        useAgainResponse.Result.ShouldBe(2u); // CodeAlreadyUsed
        useAgainResponse.ErrorMessage.ShouldBe("Code already used");
    }
}