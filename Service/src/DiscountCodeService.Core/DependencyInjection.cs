using DiscountCodeService.Core.Interfaces;
using DiscountCodeService.Core.Services;
using DiscountCodeService.Core.Validators;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DiscountCodeService.Core;

public static class DependencyInjection
{
    public static void AddCoreServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<GenerateCodesRequestValidator>();

        services.AddScoped<IDiscountCodeService, DiscountCodeApplicationService>();
        services.AddScoped<ICodeGenerator, RandomCodeGenerator>();
    }
}
