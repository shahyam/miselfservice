using HotChocolate.Data;
using Microsoft.EntityFrameworkCore;
using SemanticLayer.Data;
using SemanticLayer.GraphQL.Models;
using SemanticLayer.Models;

namespace SemanticLayer.GraphQL;

public class Query
{
    [UsePaging(IncludeTotalCount = true)]
    [UseFiltering]
    [UseSorting]
    public IQueryable<Deal> GetDeals([Service] DealsDbContext dbContext)
    {
        return dbContext.Deals.AsNoTracking();
    }

    public async Task<DealKpis> GetDealKpis(
        [Service] DealsDbContext dbContext,
        DateTime? from,
        DateTime? to,
        string? currency,
        string? dealStatus,
        string? sector,
        string? issuerCountry,
        string? listingCountry)
    {
        var baseQuery = ApplyFilters(dbContext.Deals.AsNoTracking(), from, to, currency, dealStatus, sector, issuerCountry, listingCountry);

        var totalDeals = await baseQuery.CountAsync();
        var totalDealSize = totalDeals == 0 ? 0 : await baseQuery.SumAsync(d => d.DealSize);
        var totalFees = totalDeals == 0 ? 0 : await baseQuery.SumAsync(d =>
            d.ExpenseReimbursement + d.LegalCounselFee + d.AuditFee + d.ListingFee + d.RegulatoryFee);
        var averageDealSize = totalDeals == 0 ? 0 : totalDealSize / totalDeals;
        var averageFeeBps = totalDeals == 0 ? 0 : await baseQuery.AverageAsync(d =>
            d.BaseFeeBps + d.UnderwritingFeeBps + d.ManagementFeeBps + d.SellingConcessionBps);

        var typeCounts = await baseQuery
            .GroupBy(d => d.DealType)
            .Select(g => new { DealType = g.Key, Count = g.Count() })
            .ToListAsync();

        int GetTypeCount(string dealType)
        {
            return typeCounts.FirstOrDefault(x => string.Equals(x.DealType, dealType, StringComparison.OrdinalIgnoreCase))?.Count ?? 0;
        }

        return new DealKpis
        {
            TotalDeals = totalDeals,
            TotalDealSize = totalDealSize,
            AverageDealSize = averageDealSize,
            TotalFees = totalFees,
            AverageTotalFeeBps = averageFeeBps,
            IpoCount = GetTypeCount("IPO"),
            FollowOnCount = GetTypeCount("Follow-on"),
            RightsIssueCount = GetTypeCount("Rights Issue"),
            ConvertibleCount = GetTypeCount("Convertible")
        };
    }

    public async Task<IReadOnlyList<DealTypeSummary>> GetDealTypeBreakdown(
        [Service] DealsDbContext dbContext,
        DateTime? from,
        DateTime? to,
        string? currency,
        string? dealStatus,
        string? sector,
        string? issuerCountry,
        string? listingCountry)
    {
        var baseQuery = ApplyFilters(dbContext.Deals.AsNoTracking(), from, to, currency, dealStatus, sector, issuerCountry, listingCountry);

        return await baseQuery
            .GroupBy(d => d.DealType)
            .Select(g => new DealTypeSummary
            {
                DealType = g.Key,
                DealCount = g.Count(),
                TotalDealSize = g.Sum(d => d.DealSize)
            })
            .OrderByDescending(s => s.TotalDealSize)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<SectorFeeSummary>> GetFeesBySector(
        [Service] DealsDbContext dbContext,
        DateTime? from,
        DateTime? to,
        string? currency,
        string? dealStatus,
        string? issuerCountry,
        string? listingCountry)
    {
        var baseQuery = ApplyFilters(dbContext.Deals.AsNoTracking(), from, to, currency, dealStatus, null, issuerCountry, listingCountry);

        return await baseQuery
            .GroupBy(d => d.Sector)
            .Select(g => new SectorFeeSummary
            {
                Sector = g.Key,
                DealCount = g.Count(),
                TotalDealSize = g.Sum(d => d.DealSize),
                TotalFees = g.Sum(d => d.ExpenseReimbursement + d.LegalCounselFee + d.AuditFee + d.ListingFee + d.RegulatoryFee)
            })
            .OrderByDescending(s => s.TotalFees)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<CountryDealSummary>> GetDealsByListingCountry(
        [Service] DealsDbContext dbContext,
        DateTime? from,
        DateTime? to,
        string? currency,
        string? dealStatus,
        string? sector,
        string? issuerCountry)
    {
        var baseQuery = ApplyFilters(dbContext.Deals.AsNoTracking(), from, to, currency, dealStatus, sector, issuerCountry, null);

        return await baseQuery
            .GroupBy(d => d.ListingCountry)
            .Select(g => new CountryDealSummary
            {
                Country = g.Key,
                DealCount = g.Count(),
                TotalDealSize = g.Sum(d => d.DealSize)
            })
            .OrderByDescending(s => s.TotalDealSize)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<IssuerDealSummary>> GetTopIssuers(
        [Service] DealsDbContext dbContext,
        DateTime? from,
        DateTime? to,
        string? currency,
        string? dealStatus,
        string? sector,
        string? issuerCountry,
        string? listingCountry,
        int top = 10)
    {
        var baseQuery = ApplyFilters(dbContext.Deals.AsNoTracking(), from, to, currency, dealStatus, sector, issuerCountry, listingCountry);

        return await baseQuery
            .GroupBy(d => new { d.IssuerName, d.IssuerCountry })
            .Select(g => new IssuerDealSummary
            {
                IssuerName = g.Key.IssuerName,
                IssuerCountry = g.Key.IssuerCountry,
                DealCount = g.Count(),
                TotalDealSize = g.Sum(d => d.DealSize)
            })
            .OrderByDescending(s => s.TotalDealSize)
            .Take(top <= 0 ? 10 : top)
            .ToListAsync();
    }

    private static IQueryable<Deal> ApplyFilters(
        IQueryable<Deal> query,
        DateTime? from,
        DateTime? to,
        string? currency,
        string? dealStatus,
        string? sector,
        string? issuerCountry,
        string? listingCountry)
    {
        if (from.HasValue)
        {
            query = query.Where(d => d.PricingDate >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(d => d.PricingDate <= to.Value);
        }

        if (!string.IsNullOrWhiteSpace(currency))
        {
            query = query.Where(d => d.Currency == currency);
        }

        if (!string.IsNullOrWhiteSpace(dealStatus))
        {
            query = query.Where(d => d.DealStatus == dealStatus);
        }

        if (!string.IsNullOrWhiteSpace(sector))
        {
            query = query.Where(d => d.Sector == sector);
        }

        if (!string.IsNullOrWhiteSpace(issuerCountry))
        {
            query = query.Where(d => d.IssuerCountry == issuerCountry);
        }

        if (!string.IsNullOrWhiteSpace(listingCountry))
        {
            query = query.Where(d => d.ListingCountry == listingCountry);
        }

        return query;
    }
}
