namespace DiscountCodeService.Core.Enums;

public enum UseCodeResult
{
    Success = 0,
    CodeNotFound = 1,
    CodeAlreadyUsed = 2,
    InvalidCodeFormat = 3,
    DatabaseError = 4
}