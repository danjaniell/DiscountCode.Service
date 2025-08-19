using DiscountCodeService.Api.Services;
using DiscountCodeService.Core.Interfaces;
using DiscountCodeService.Core.Services;
using DiscountCodeService.Core.Validators;
using DiscountCodeService.Infrastructure.Data;
using DiscountCodeService.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddGrpc();

builder.Services.AddDbContext<DiscountCodeContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddValidatorsFromAssemblyContaining<GenerateCodesRequestValidator>();

builder.Services.AddScoped<IDiscountCodeService, DiscountCodeApplicationService>();

builder.Services.AddScoped<ICodeGenerator, RandomCodeGenerator>();
builder.Services.AddScoped<IDiscountCodeRepository, DiscountCodeRepository>();

var app = builder.Build();

app.MapGrpcService<DiscountCodeGrpcService>();

app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

await UpdateDatabase(app);

app.Run();

static async Task UpdateDatabase(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<DiscountCodeContext>();

    if (app.Environment.IsDevelopment())
    {
        await context.Database.MigrateAsync();
    }
}