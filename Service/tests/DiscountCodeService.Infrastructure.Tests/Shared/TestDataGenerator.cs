using Bogus;

namespace DiscountCodeService.Infrastructure.Tests.Shared;

public static class TestDataGenerator
{
    private static readonly Faker Faker = new();

    public static List<string> GenerateValidCodes(int count, int length = 8)
    {
        return Enumerable.Range(0, count)
            .Select(_ => Faker.Random.AlphaNumeric(length).ToUpper())
            .ToList();
    }

    public static List<string> GenerateUniqueCodes(int count, int length = 8)
    {
        var codes = new HashSet<string>();
        while (codes.Count < count)
        {
            codes.Add(Faker.Random.AlphaNumeric(length).ToUpper());
        }
        return codes.ToList();
    }

    public static string GenerateValidCode(int length = 8)
    {
        return Faker.Random.AlphaNumeric(length).ToUpper();
    }

    public static List<string> GenerateMixedCodes(int uniqueCount, int duplicateCount, int length = 8)
    {
        var uniqueCodes = GenerateUniqueCodes(uniqueCount, length);
        var allCodes = new List<string>(uniqueCodes);

        for (int i = 0; i < duplicateCount; i++)
        {
            allCodes.Add(uniqueCodes[i % uniqueCodes.Count]);
        }

        return allCodes;
    }
}