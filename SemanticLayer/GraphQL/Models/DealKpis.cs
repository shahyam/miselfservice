namespace SemanticLayer.GraphQL.Models;

public class DealKpis
{
    public int TotalDeals { get; init; }
    public decimal TotalDealSize { get; init; }
    public decimal AverageDealSize { get; init; }
    public decimal TotalFees { get; init; }
    public decimal AverageTotalFeeBps { get; init; }
    public int IpoCount { get; init; }
    public int FollowOnCount { get; init; }
    public int RightsIssueCount { get; init; }
    public int ConvertibleCount { get; init; }
}
