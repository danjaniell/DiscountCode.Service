using DiscountCodeService.Core.DTOs;
using DiscountCodeService.Core.Enums;

namespace DiscountCodeService.Core.Interfaces;

public record GenerateCodesResult(bool Success, List<string> Codes, string? ErrorMessage = null);

public interface IDiscountCodeService
{
    Task<GenerateCodesResult> GenerateCodesAsync(GenerateCodesRequest request);
    Task<(UseCodeResult Result, string? ErrorMessage)> UseCodeAsync(UseCodeRequest request);
}