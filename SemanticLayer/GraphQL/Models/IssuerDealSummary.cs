namespace SemanticLayer.GraphQL.Models;

public class IssuerDealSummary
{
    public string IssuerName { get; init; } = string.Empty;
    public string IssuerCountry { get; init; } = string.Empty;
    public int DealCount { get; init; }
    public decimal TotalDealSize { get; init; }
}
