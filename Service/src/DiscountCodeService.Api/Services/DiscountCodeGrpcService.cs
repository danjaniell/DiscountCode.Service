using Grpc.Core;
using DiscountCodeService.Api.Protos;
using DiscountCodeService.Core.DTOs;
using DiscountCodeService.Core.Interfaces;

namespace DiscountCodeService.Api.Services;

public class DiscountCodeGrpcService(
    IDiscountCodeService discountCodeService,
    ILogger<DiscountCodeGrpcService> logger) : Protos.DiscountCodeService.DiscountCodeServiceBase
{
    public override async Task<GenerateResponse> GenerateCodes(GenerateRequest request, ServerCallContext context)
    {
        try
        {
            var serviceRequest = new GenerateCodesRequest
            {
                Count = request.Count,
                Length = request.Length
            };

            var result = await discountCodeService.GenerateCodesAsync(serviceRequest);

            return new GenerateResponse
            {
                Result = result.Success,
                Codes = { result.Success ? result.Codes : new List<string>() },
                ErrorMessage = result.ErrorMessage ?? ""
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error in GenerateCodes gRPC endpoint");
            return new GenerateResponse
            {
                Result = false,
                ErrorMessage = "Internal server error"
            };
        }
    }

    public override async Task<Protos.UseCodeResponse> UseCode(Protos.UseCodeRequest request, ServerCallContext context)
    {
        try
        {
            var serviceRequest = new Core.DTOs.UseCodeRequest
            {
                Code = request.Code
            };

            var (result, errorMessage) = await discountCodeService.UseCodeAsync(serviceRequest);

            return new Protos.UseCodeResponse
            {
                Result = (uint)result,
                ErrorMessage = errorMessage ?? ""
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error in UseCode gRPC endpoint");
            return new Protos.UseCodeResponse
            {
                Result = 4,
                ErrorMessage = "Internal server error"
            };
        }
    }
}