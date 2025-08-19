namespace DiscountCodeService.Core.Interfaces;

public interface ICodeGenerator
{
    string Generate(int length);
    List<string> GenerateBatch(int count, int length);
}
