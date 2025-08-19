using DiscountCodeService.Core.Interfaces;
using System.Security.Cryptography;

namespace DiscountCodeService.Core.Services;

public class RandomCodeGenerator : ICodeGenerator
{
    private static readonly char[] Charset = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToCharArray();

    public string Generate(int length)
    {
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[length];
        rng.GetBytes(bytes);

        return new string(Array.ConvertAll(bytes, b => Charset[b % Charset.Length]));
    }

    public List<string> GenerateBatch(int count, int length)
    {
        var codes = new List<string>(count);
        for (int i = 0; i < count; i++)
        {
            codes.Add(Generate(length));
        }
        return codes;
    }
}
