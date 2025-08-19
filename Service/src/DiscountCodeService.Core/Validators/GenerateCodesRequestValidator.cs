using FluentValidation;
using DiscountCodeService.Core.DTOs;

namespace DiscountCodeService.Core.Validators;

public class GenerateCodesRequestValidator : AbstractValidator<GenerateCodesRequest>
{
    public GenerateCodesRequestValidator()
    {
        RuleFor(x => x.Count)
            .GreaterThan(0u)
            .WithMessage("Count must be greater than 0")
            .LessThanOrEqualTo(2000u)
            .WithMessage("Count cannot exceed 2000 codes per request");

        RuleFor(x => x.Length)
            .InclusiveBetween(7u, 8u)
            .WithMessage("Code length must be 7 or 8 characters");
    }
}