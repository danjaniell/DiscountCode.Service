# Discount Code Service

A gRPC service for generating and managing unique discount codes, built with .NET 9 and Clean Architecture.

## Architecture Overview

This system uses Clean Architecture with three layers:
- **Core**: Business logic, domain models, and validation rules
- **Infrastructure**: Data access and external services
- **API**: gRPC presentation layer

## Design Decisions

### gRPC Protocol
- Binary protocol with better performance than REST
- Type-safe contracts (protobuf)
- Suitable for service-to-service communication
- [gRPC for .NET](https://grpc.io/docs/languages/csharp/)

### PostgreSQL Database
- ACID compliance ensures data consistency
- Unique constraints handle code collision detection
- Good concurrent performance for parallel requests
- Reliable for transactional systems
- [PostgreSQL](https://www.postgresql.org/)

### Clean Architecture
- Business logic separated from infrastructure
- Easy to test with dependency injection
- Can swap implementations without changing core logic
- Follows SOLID principles

### Code Generation
- Uses cryptographic random number generator
- Database unique constraints prevent duplicates
- Retry mechanism handles collisions automatically
- Supports 7-8 character alphanumeric codes

### Validation
- [FluentValidation](https://docs.fluentvalidation.net/) for clear, testable rules
- Input validation at service boundaries
- 2000-code limit per request as specified
- Alphanumeric-only code validation

### Testing
- Unit tests for business logic with mocking
- Integration tests with real database using [TestContainers](https://dotnet.testcontainers.org/)
- End-to-end gRPC tests
- [Bogus](https://github.com/bchavez/Bogus) library for realistic test data
- [Shouldly](https://docs.shouldly.org/) for fluent assertions

## Requirements Met

- Persistent storage via PostgreSQL with [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- 7-8 character random codes that cannot repeat
- One-time use tracking with IsUsed flag
- Unlimited generation requests supported
- 2000 code maximum per single request
- Parallel request processing capability
- Comprehensive test coverage

## Technology Stack

### Core Dependencies
- [.NET 9](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [Npgsql.EntityFrameworkCore.PostgreSQL](https://www.npgsql.org/efcore/)
- [FluentValidation](https://docs.fluentvalidation.net/)
- [Serilog](https://serilog.net/)

### gRPC & Communication
- [Grpc.AspNetCore](https://www.nuget.org/packages/Grpc.AspNetCore)
- [Grpc.Net.Client](https://www.nuget.org/packages/Grpc.Net.Client)
- [Grpc.Tools](https://www.nuget.org/packages/Grpc.Tools)

### Testing Framework
- [xUnit](https://xunit.net/)
- [TestContainers](https://dotnet.testcontainers.org/)
- [Moq](https://github.com/moq/moq4)
- [Shouldly](https://docs.shouldly.org/)
- [Bogus](https://github.com/bchavez/Bogus)
- [Microsoft.AspNetCore.Mvc.Testing](https://docs.microsoft.com/en-us/aspnet/core/test/integration-tests)

### Infrastructure
- [PostgreSQL](https://www.postgresql.org/)
- [Docker](https://www.docker.com/)
- [Docker Compose](https://docs.docker.com/compose/)

## Running the Service

### Local Development
```bash
dotnet build DiscountCodeService.sln
dotnet run --project src/DiscountCodeService.Api
```

### Docker
```bash
docker compose up --build -d
docker compose down -v
```

Make sure to create and configure the .env (.env.sample was provided)

The service will be available on:
- gRPC: localhost:5095
- HTTP: localhost:5085
- PostgreSQL: localhost:5454

### Testing
```bash
# Run test script
./scripts/test_script.sh
```

## Project Structure
```
src/
├── DiscountCodeService.Core/         # Business logic
├── DiscountCodeService.Infrastructure/ # Data access
└── DiscountCodeService.Api/          # gRPC service
tests/
├── DiscountCodeService.Core.Tests/
├── DiscountCodeService.Infrastructure.Tests/
└── DiscountCodeService.Api.Tests/
```