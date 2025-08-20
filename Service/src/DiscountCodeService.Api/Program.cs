using DiscountCodeService.Api;
using DiscountCodeService.Api.Services;
using DiscountCodeService.Core;
using DiscountCodeService.Infrastructure;
using DiscountCodeService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

var builder = WebApplication.CreateBuilder(args);

builder.AddApplicationServices();

builder.Services.AddInfraServices(builder.Configuration);

builder.Services.AddCoreServices();

var app = builder.Build();

app.MapGrpcService<DiscountCodeGrpcService>();

app.MapHealthChecks("/healthz");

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

/********************************************
 * DO NOT DELETE!                           *
 * This is needed for the Integration Tests *
 * ******************************************/
[ExcludeFromCodeCoverage]
#pragma warning disable S1118 // Utility classes should not have public constructors
public partial class Program { }
#pragma warning restore S1118 // Utility classes should not have public constructors