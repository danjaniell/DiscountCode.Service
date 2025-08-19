namespace DiscountCodeService.Core.DTOs;

public class GenerateCodesRequest
{
    public uint Count { get; set; }
    public uint Length { get; set; }
}