using Microsoft.AspNetCore.Mvc;
using SemanticLayer.Data;
using SemanticLayer.GraphQL;
using SemanticLayer.GraphQL.Models;

namespace SemanticLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QlikSenseController : ControllerBase
{
    private readonly Query _graphQLQuery;
    private readonly DealsDbContext _dbContext;
    private readonly ILogger<QlikSenseController> _logger;

    public QlikSenseController(Query graphQLQuery, DealsDbContext dbContext, ILogger<QlikSenseController> logger)
    {
        _graphQLQuery = graphQLQuery;
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Get deal KPIs (summary statistics)
    /// </summary>
    [HttpGet("kpis")]
    public async Task<ActionResult<DealKpis>> GetDealKpis(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? currency,
        [FromQuery] string? dealStatus,
        [FromQuery] string? sector,
        [FromQuery] string? issuerCountry,
        [FromQuery] string? listingCountry)
    {
        try
        {
            var kpis = await _graphQLQuery.GetDealKpis(_dbContext, from, to, currency, dealStatus, sector, issuerCountry, listingCountry);
            return Ok(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving deal KPIs");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get deal breakdown by type
    /// </summary>
    [HttpGet("deal-type-breakdown")]
    public async Task<ActionResult<IEnumerable<DealTypeSummary>>> GetDealTypeBreakdown(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? currency,
        [FromQuery] string? dealStatus,
        [FromQuery] string? sector,
        [FromQuery] string? issuerCountry,
        [FromQuery] string? listingCountry)
    {
        try
        {
            var result = await _graphQLQuery.GetDealTypeBreakdown(_dbContext, from, to, currency, dealStatus, sector, issuerCountry, listingCountry);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving deal type breakdown");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get fees aggregated by sector
    /// </summary>
    [HttpGet("fees-by-sector")]
    public async Task<ActionResult<IEnumerable<SectorFeeSummary>>> GetFeesBySector(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? currency,
        [FromQuery] string? dealStatus,
        [FromQuery] string? issuerCountry,
        [FromQuery] string? listingCountry)
    {
        try
        {
            var result = await _graphQLQuery.GetFeesBySector(_dbContext, from, to, currency, dealStatus, issuerCountry, listingCountry);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving fees by sector");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get deals aggregated by listing country
    /// </summary>
    [HttpGet("deals-by-country")]
    public async Task<ActionResult<IEnumerable<CountryDealSummary>>> GetDealsByListingCountry(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? currency,
        [FromQuery] string? dealStatus,
        [FromQuery] string? sector,
        [FromQuery] string? issuerCountry)
    {
        try
        {
            var result = await _graphQLQuery.GetDealsByListingCountry(_dbContext, from, to, currency, dealStatus, sector, issuerCountry);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving deals by country");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get top issuers by deal activity
    /// </summary>
    [HttpGet("top-issuers")]
    public async Task<ActionResult<IEnumerable<IssuerDealSummary>>> GetTopIssuers(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? currency,
        [FromQuery] string? dealStatus,
        [FromQuery] string? sector,
        [FromQuery] string? issuerCountry,
        [FromQuery] string? listingCountry,
        [FromQuery] int top = 10)
    {
        try
        {
            var result = await _graphQLQuery.GetTopIssuers(_dbContext, from, to, currency, dealStatus, sector, issuerCountry, listingCountry, top);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving top issuers");
            return StatusCode(500, "Internal server error");
        }
    }
}
