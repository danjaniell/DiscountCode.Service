FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["src/DiscountCodeService.Api/DiscountCodeService.Api.csproj", "src/DiscountCodeService.Api/"]
COPY ["src/DiscountCodeService.Infrastructure/DiscountCodeService.Infrastructure.csproj", "src/DiscountCodeService.Infrastructure/"]
COPY ["src/DiscountCodeService.Core/DiscountCodeService.Core.csproj", "src/DiscountCodeService.Core/"]

RUN dotnet restore "src/DiscountCodeService.Api/DiscountCodeService.Api.csproj"

COPY . .

WORKDIR "/src/src/DiscountCodeService.Api"
RUN dotnet build "DiscountCodeService.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DiscountCodeService.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

RUN groupadd -r appuser && useradd -r -g appuser appuser
RUN chown -R appuser:appuser /app
USER appuser

ENTRYPOINT ["dotnet", "DiscountCodeService.Api.dll"]