using DiscountCodeService.Core.Enums;

namespace DiscountCodeService.Core.Interfaces;

public record UseCodeResponse(UseCodeResult ResultCode, string? ErrorMessage = null);

public interface IDiscountCodeRepository
{
    Task<List<string>> TryInsertCodes(List<string> codes);
    Task<UseCodeResponse> TryUseCode(string code);
}