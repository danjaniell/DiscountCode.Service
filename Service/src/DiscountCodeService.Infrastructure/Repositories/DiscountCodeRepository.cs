using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DiscountCodeService.Core.Entities;
using DiscountCodeService.Core.Enums;
using DiscountCodeService.Core.Interfaces;
using DiscountCodeService.Infrastructure.Data;

namespace DiscountCodeService.Infrastructure.Repositories;

public class DiscountCodeRepository(DiscountCodeContext context, ILogger<DiscountCodeRepository> logger) : IDiscountCodeRepository
{
    public async Task<List<string>> TryInsertCodes(List<string> codes)
    {
        var successful = new List<string>();

        foreach (var code in codes)
        {
            try
            {
                context.DiscountCodes.Add(new DiscountCode { Code = code });
                await context.SaveChangesAsync();
                successful.Add(code);
            }
            catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
            {
                context.ChangeTracker.Clear();
                logger.LogDebug("Duplicate detected for: {Code}", code);
            }
        }

        return successful;
    }

    public async Task<UseCodeResponse> TryUseCode(string code)
    {
        try
        {
            var discountCode = await context.DiscountCodes
                .FirstOrDefaultAsync(dc => dc.Code == code);

            if (discountCode == null)
            {
                return new UseCodeResponse(UseCodeResult.CodeNotFound, "Code not found");
            }

            if (discountCode.IsUsed)
            {
                return new UseCodeResponse(UseCodeResult.CodeAlreadyUsed, "Code already used");
            }

            discountCode.IsUsed = true;
            discountCode.UsedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();

            return new UseCodeResponse(UseCodeResult.Success);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database error while using code: {Code}", code);
            return new UseCodeResponse(UseCodeResult.DatabaseError, "Database error");
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        return ex.InnerException?.Message?.Contains("duplicate key") == true ||
               ex.InnerException?.Message?.Contains("UNIQUE constraint") == true;
    }
}