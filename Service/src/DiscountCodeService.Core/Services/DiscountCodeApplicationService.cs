using FluentValidation;
using DiscountCodeService.Core.DTOs;
using DiscountCodeService.Core.Enums;
using DiscountCodeService.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace DiscountCodeService.Core.Services;

public class DiscountCodeApplicationService(
    ICodeGenerator codeGenerator,
    IDiscountCodeRepository repository,
    IValidator<GenerateCodesRequest> generateValidator,
    IValidator<UseCodeRequest> useCodeValidator,
    ILogger<DiscountCodeApplicationService> logger) : IDiscountCodeService
{
    public async Task<GenerateCodesResult> GenerateCodesAsync(GenerateCodesRequest request)
    {
        var validationResult = await generateValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return new GenerateCodesResult(false, [], errors);
        }

        try
        {
            var codes = new List<string>();
            var attempts = 0;
            var maxAttempts = (int)request.Count * 3;

            logger.LogInformation("Generating {Count} codes of length {Length}", request.Count, request.Length);

            while (codes.Count < request.Count && attempts < maxAttempts)
            {
                var batchSize = Math.Min(500, (int)request.Count - codes.Count);
                var batch = codeGenerator.GenerateBatch(batchSize, (int)request.Length);
                var successful = await repository.TryInsertCodes(batch);
                codes.AddRange(successful);
                attempts += batch.Count;

                logger.LogDebug("Generated batch: {BatchSize}, Successful: {Successful}, Total: {Total}",
                    batchSize, successful.Count, codes.Count);
            }

            var success = codes.Count == request.Count;
            logger.LogInformation("Code generation result: {Success}, Generated: {Count}/{Requested}",
                success, codes.Count, request.Count);

            return new GenerateCodesResult(
                success,
                success ? codes : [],
                success ? null : "Failed to generate requested number of unique codes");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error generating codes");
            return new GenerateCodesResult(false, [], "Internal server error");
        }
    }

    public async Task<(UseCodeResult Result, string? ErrorMessage)> UseCodeAsync(UseCodeRequest request)
    {
        var validationResult = await useCodeValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return (UseCodeResult.InvalidCodeFormat, errors);
        }

        try
        {
            logger.LogInformation("Attempting to use code: {Code}", request.Code);

            var result = await repository.TryUseCode(request.Code);

            logger.LogInformation("Use code result: {Result} for code: {Code}", result.ResultCode, request.Code);

            return (result.ResultCode, result.ErrorMessage);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error using code {Code}", request.Code);
            return (UseCodeResult.DatabaseError, "Internal server error");
        }
    }
}