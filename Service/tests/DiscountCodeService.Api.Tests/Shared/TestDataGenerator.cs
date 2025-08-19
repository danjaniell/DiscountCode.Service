using Bogus;
using DiscountCodeService.Api.Protos;

namespace DiscountCodeService.Api.Tests.Shared;

public static class TestDataGenerator
{
    private static readonly Faker Faker = new();

    public static GenerateRequest ValidGenerateRequest() => new()
    {
        Count = (uint)Faker.Random.Int(1, 100),
        Length = (uint)Faker.Random.Int(7, 8)
    };

    public static GenerateRequest SmallGenerateRequest() => new()
    {
        Count = 5,
        Length = 8
    };

    public static GenerateRequest InvalidCountRequest() => new()
    {
        Count = 3000,
        Length = 8
    };

    public static UseCodeRequest ValidUseCodeRequest() => new()
    {
        Code = Faker.Random.AlphaNumeric(8).ToUpper()
    };

    public static UseCodeRequest InvalidUseCodeRequest() => new()
    {
        Code = "INVALID!"
    };
}