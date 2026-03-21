# Qlik Sense Integration Guide

## Overview

This guide explains how to connect Qlik Sense to the MI Self-Service Semantic Layer using the REST API and API key authentication.

The Qlik Sense integration provides REST endpoints that wrap the existing GraphQL API, ensuring a single source of truth for business logic and data access patterns.

## Architecture

- **GraphQL API** (`/graphql`): Core API with advanced querying capabilities
- **REST API** (`/api/qliksense`): Simplified REST endpoints for Qlik Sense, powered by the GraphQL API
- **Authentication**: API key-based authentication for REST endpoints

## API Endpoints

The following endpoints are available for Qlik Sense integration:

### Base URL
```
http://localhost:5000/api/qliksense/
```

### Authentication
All API requests require the `X-API-Key` header:

```
X-API-Key: your-api-key-here
```

### Available Endpoints

All endpoints provide aggregated reporting data. For detailed deal data, use the GraphQL API directly.

### 1. Get Deal KPIs (Summary Statistics)
**Endpoint:** `GET /api/qliksense/kpis`

**Query Parameters:** (Same filter parameters as deals endpoint)

**Example Request:**
```
GET /api/qliksense/kpis?from=2024-01-01&to=2024-12-31
Headers: X-API-Key: dev-key-12345
```

**Response:**
```json
{
  "totalDeals": 150,
  "totalDealSize": 45000000000,
  "averageDealSize": 300000000,
  "totalFees": 1125000000,
  "averageTotalFeeBps": 2500,
  "ipoCount": 80,
  "followOnCount": 45,
  "rightsIssueCount": 20,
  "convertibleCount": 5
}
```

---

### 2. Get Deal Type Breakdown
**Endpoint:** `GET /api/qliksense/deal-type-breakdown`

**Query Parameters:** (Same filter parameters as deals endpoint)

**Response:**
```json
[
  {
    "dealType": "IPO",
    "dealCount": 80,
    "totalDealSize": 24000000000
  },
  {
    "dealType": "Follow-on",
    "dealCount": 45,
    "totalDealSize": 15000000000
  }
]
```

---

### 3. Get Fees by Sector
**Endpoint:** `GET /api/qliksense/fees-by-sector`

**Query Parameters:** (Same filter parameters as deals endpoint, except `sector`)

**Response:**
```json
[
  {
    "sector": "Technology",
    "dealCount": 45,
    "totalDealSize": 18000000000,
    "totalFees": 450000000
  },
  {
    "sector": "Healthcare",
    "dealCount": 32,
    "totalDealSize": 12000000000,
    "totalFees": 300000000
  }
]
```

---

### 4. Get Deals by Country
**Endpoint:** `GET /api/qliksense/deals-by-country`

**Query Parameters:** (Same filter parameters as deals endpoint, except `listingCountry`)

**Response:**
```json
[
  {
    "country": "United States",
    "dealCount": 120,
    "totalDealSize": 36000000000
  },
  {
    "country": "Canada",
    "dealCount": 20,
    "totalDealSize": 6000000000
  }
]
```

---

### 5. Get Top Issuers
**Endpoint:** `GET /api/qliksense/top-issuers`

**Query Parameters:**
- All standard filter parameters (from, to, currency, etc.)
- `top` (int, default: 10): Number of top issuers to return

**Response:**
```json
[
  {
    "issuerName": "ABC Corporation",
    "issuerCountry": "United States",
    "dealCount": 5,
    "totalDealSize": 2500000000
  },
  {
    "issuerName": "XYZ Industries",
    "issuerCountry": "Canada",
    "dealCount": 4,
    "totalDealSize": 1800000000
  }
]
```

---

## Configuration

### Setting the API Key

The API key is configured in `appsettings.json`:

**Production:**
```json
{
  "API": {
    "ApiKey": "your-secure-api-key-here"
  }
}
```

**Development:**
```json
{
  "API": {
    "ApiKey": "dev-key-12345"
  }
}
```

Or set via environment variable:
```bash
export API_KEY="your-secure-api-key-here"
```

### Important Security Notes

⚠️ **Never commit production API keys to version control**

For production:
1. Use a strong, randomly generated API key
2. Store API keys in environment variables or secure configuration management
3. Rotate API keys periodically
4. Use HTTPS for all API communications
5. Consider implementing IP whitelisting if possible

---

## Connecting Qlik Sense

### Step 1: Create a REST Connector in Qlik Sense

1. Open Qlik Sense
2. Go to Data Connections
3. Create a new "REST API" connection
4. Configure the following:
   - **URL:** `http://localhost:5000/api/qliksense/`
   - **Authentication:** Custom
   - **Headers:** Add `X-API-Key: dev-key-12345` (use your actual key)

### Step 2: Load Data from Each Endpoint

The REST endpoints provide pre-aggregated reporting data optimized for Qlik Sense. In your Qlik Sense script, use the REST connector to load data:

```
// Load Deal KPIs
DealKPIs:
REST GET "http://localhost:5000/api/qliksense/kpis"
(URL is "http://localhost:5000/api/qliksense/kpis", 
Headers is "X-API-Key: dev-key-12345");

// Load Deal Type Breakdown
DealTypes:
REST GET "http://localhost:5000/api/qliksense/deal-type-breakdown"
(URL is "http://localhost:5000/api/qliksense/deal-type-breakdown", 
Headers is "X-API-Key: dev-key-12345");

// Load Fees by Sector
FeesBySector:
REST GET "http://localhost:5000/api/qliksense/fees-by-sector"
(URL is "http://localhost:5000/api/qliksense/fees-by-sector", 
Headers is "X-API-Key: dev-key-12345");

// Load Deals by Country
DealsByCountry:
REST GET "http://localhost:5000/api/qliksense/deals-by-country"
(URL is "http://localhost:5000/api/qliksense/deals-by-country", 
Headers is "X-API-Key: dev-key-12345");

// Load Top Issuers
TopIssuers:
REST GET "http://localhost:5000/api/qliksense/top-issuers?top=20"
(URL is "http://localhost:5000/api/qliksense/top-issuers?top=20", 
Headers is "X-API-Key: dev-key-12345");
```

### Step 3: For Detailed Deal Data (Optional)

If you need detailed deal-level data beyond the aggregated reports, you can query the GraphQL endpoint directly:

```
// For GraphQL queries, use an HTTP request or GraphQL data connector
// GraphQL Endpoint: http://localhost:5000/graphql
// Note: GraphQL endpoint does not require API key authentication
```

Example GraphQL query to get all deals:
```graphql
query {
  deals(first: 200) {
    nodes {
      dealId
      dealName
      dealSize
      sector
      dealType
      issuerCountry
      listingCountry
    }
  }
}
```

### Step 4: Testing the Connection

Test the API endpoint using curl:

```bash
curl -H "X-API-Key: dev-key-12345" \
  "http://localhost:5000/api/qliksense/kpis"
```

Or using PowerShell:

```powershell
$headers = @{"X-API-Key" = "dev-key-12345"}
Invoke-WebRequest -Uri "http://localhost:5000/api/qliksense/kpis" `
  -Headers $headers | ConvertFrom-Json
```

## Implementation Details

### Design Pattern

The Qlik Sense integration uses a **wrapper pattern** where REST endpoints serve as thin wrappers around the existing GraphQL API:

1. **Unified Business Logic**: All filtering, aggregation, and calculation logic lives in the GraphQL Query class
2. **Single Source of Truth**: Both GraphQL and REST endpoints use identical logic
3. **Zero Duplication**: No redundant business logic between GraphQL and REST APIs
4. **Maintainability**: Changes to business logic only need to be made once

### Technology Stack

- **GraphQL API**: HotChocolate GraphQL server
- **REST Endpoints**: ASP.NET Core Controllers
- **Authentication**: Custom API key middleware
- **Database**: SQLite with Entity Framework Core

## Performance Considerations

- **Pagination:** Use `skip` and `take` parameters to paginate large datasets
- **Filtering:** Apply filters on the API side to reduce data transfer
- **Caching:** Consider caching results in Qlik Sense for frequently accessed data
- **Rate Limiting:** Currently not implemented but can be added if needed

---

## Troubleshooting

### 401 Unauthorized
- Verify the API key in the `X-API-Key` header
- Check that the key matches the configured value in `appsettings.json`

### 404 Not Found
- Verify the endpoint URL is correct
- Ensure the API server is running

### 500 Internal Server Error
- Check the server logs for detailed error messages
- Verify database connection is working
- Check that the CSV data file exists and is valid

### No Data Returned
- Verify the filters are correct for your data
- Check the date ranges (use ISO 8601 format: YYYY-MM-DD)
- Ensure case sensitivity in string filters (should be case-insensitive)

---

## Future Enhancements

Possible future improvements:
- [ ] GraphQL support for Qlik Sense
- [ ] Webhook notifications for data changes
- [ ] Rate limiting and usage quotas
- [ ] Audit logging for API access
- [ ] OAuth2/OIDC authentication
- [ ] Custom report generation endpoints

---

## Files Modified

- `Program.cs` - Added Query service registration and controller mapping
- `appsettings.json` - Added API key configuration
- `appsettings.Development.json` - Added development API key
- `Controllers/QlikSenseController.cs` - New REST API controller that calls GraphQL API
- `Middleware/ApiKeyAuthenticationMiddleware.cs` - New authentication middleware
