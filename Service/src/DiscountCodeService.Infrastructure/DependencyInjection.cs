using DiscountCodeService.Core.Interfaces;
using DiscountCodeService.Core.Services;
using DiscountCodeService.Infrastructure.Data;
using DiscountCodeService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DiscountCodeService.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfraServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DiscountCodeContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IDiscountCodeRepository, DiscountCodeRepository>();

        services.AddHealthChecks().AddDbContextCheck<DiscountCodeContext>();
    }
}
