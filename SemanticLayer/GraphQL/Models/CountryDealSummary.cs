namespace SemanticLayer.GraphQL.Models;

public class CountryDealSummary
{
    public string Country { get; init; } = string.Empty;
    public int DealCount { get; init; }
    public decimal TotalDealSize { get; init; }
}
