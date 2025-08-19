using Bogus;
using DiscountCodeService.Core.DTOs;

namespace DiscountCodeService.Core.Tests.Shared;

public static class TestDataGenerator
{
    private static readonly Faker Faker = new();

    public static GenerateCodesRequest ValidGenerateRequest() => new()
    {
        Count = (uint)Faker.Random.Int(1, 100),
        Length = (uint)Faker.Random.Int(7, 8)
    };

    public static GenerateCodesRequest MinimumValidRequest() => new()
    {
        Count = 1,
        Length = 7
    };

    public static GenerateCodesRequest MaximumValidRequest() => new()
    {
        Count = 2000,
        Length = 8
    };

    public static GenerateCodesRequest InvalidCountRequest() => new()
    {
        Count = 3000,
        Length = 8
    };

    public static GenerateCodesRequest ZeroCountRequest() => new()
    {
        Count = 0,
        Length = 8
    };

    public static GenerateCodesRequest InvalidLengthRequest() => new()
    {
        Count = 10,
        Length = 5
    };

    public static UseCodeRequest ValidUseCodeRequest() => new()
    {
        Code = Faker.Random.AlphaNumeric(8).ToUpper()
    };

    public static UseCodeRequest Valid7CharCodeRequest() => new()
    {
        Code = Faker.Random.AlphaNumeric(7).ToUpper()
    };

    public static UseCodeRequest EmptyCodeRequest() => new()
    {
        Code = string.Empty
    };

    public static UseCodeRequest TooShortCodeRequest() => new()
    {
        Code = "SHORT"
    };

    public static UseCodeRequest TooLongCodeRequest() => new()
    {
        Code = "TOOLONGCODE"
    };

    public static UseCodeRequest InvalidCharacterCodeRequest() => new()
    {
        Code = "INVALID!"
    };
}