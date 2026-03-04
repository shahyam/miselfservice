namespace SemanticLayer.GraphQL.Models;

public class DealTypeSummary
{
    public string DealType { get; init; } = string.Empty;
    public int DealCount { get; init; }
    public decimal TotalDealSize { get; init; }
}
