using FluentValidation;
using DiscountCodeService.Core.DTOs;

namespace DiscountCodeService.Core.Validators;

public class UseCodeRequestValidator : AbstractValidator<UseCodeRequest>
{
    public UseCodeRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage("Code cannot be empty")
            .Length(7, 8)
            .WithMessage("Code must be 7-8 characters long")
            .Must(BeAlphanumeric)
            .WithMessage("Code must contain only letters and numbers");
    }

    private static bool BeAlphanumeric(string code)
    {
        return !string.IsNullOrWhiteSpace(code) && code.All(char.IsLetterOrDigit);
    }
}