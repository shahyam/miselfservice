namespace SemanticLayer.GraphQL.Models;

public class SectorFeeSummary
{
    public string Sector { get; init; } = string.Empty;
    public decimal TotalFees { get; init; }
    public decimal TotalDealSize { get; init; }
    public int DealCount { get; init; }
}
