# Qlik Sense Integration Guide

This guide provides step-by-step instructions for integrating the MI Self-Service Semantic Layer with Qlik Sense.

## Table of Contents

1. [Quick Start](#quick-start)
2. [Prerequisites](#prerequisites)
3. [Phase 1: Prepare the API](#phase-1-prepare-the-api)
4. [Phase 2: Set Up Qlik Sense Connection](#phase-2-set-up-qlik-sense-connection)
5. [Phase 3: Load Data](#phase-3-load-data)
6. [Phase 4: Create Visualizations](#phase-4-create-visualizations)
7. [Phase 5: Add Interactivity](#phase-5-add-interactivity)
8. [Phase 6: Deploy to Production](#phase-6-deploy-to-production)
9. [Troubleshooting](#troubleshooting)

---

## Quick Start

### For Developers (Testing)

```powershell
# 1. Start the API
cd C:\Dev\miselfservice\SemanticLayer
dotnet run

# 2. Test in another terminal
$headers = @{"X-API-Key" = "dev-key-12345"}
Invoke-RestMethod -Uri "http://localhost:5000/api/qliksense/kpis" -Headers $headers
```

### For Qlik Administrators

1. Create new Qlik Sense app
2. Add the **Data Load Script** (see Phase 3)
3. Click **Load data**
4. Create visualizations from the loaded tables

---

## Prerequisites

### Required

- **Qlik Sense** (13.0 or later)
- **MI Semantic Layer** running and accessible
- **REST API access** to the Semantic Layer
- **Valid API Key** for authentication

### Network

- Qlik Sense must be able to reach the API server (port 5000)
- Firewall rules configured for HTTP/HTTPS traffic
- DNS resolution working (if using domain names)

---

# Phase 1: Prepare the API

## Step 1: Start the API Server

### Development Environment

Navigate to the SemanticLayer directory and start the server:

```powershell
cd C:\Dev\miselfservice\SemanticLayer
dotnet run
```

Expected output:
```
Now listening on: http://localhost:5000
Now listening on: https://localhost:5001
Application started. Press Ctrl+C to stop.
```

### Production Environment

```powershell
cd C:\Dev\miselfservice\SemanticLayer
dotnet publish -c Release -o ./publish
cd publish
dotnet SemanticLayer.dll --urls "https://0.0.0.0:443"
```

## Step 2: Test the API

Test connectivity from your machine:

```powershell
# Test KPIs endpoint
$headers = @{"X-API-Key" = "dev-key-12345"}
$response = Invoke-RestMethod `
  -Uri "http://localhost:5000/api/qliksense/kpis" `
  -Headers $headers `
  -Method Get

$response | ConvertTo-Json
```

Expected response:
```json
{
  "totalDeals": 150,
  "totalDealSize": 45000000000,
  "totalFees": 1125000000,
  "averageDealSize": 300000000,
  "averageTotalFeeBps": 2500,
  "ipoCount": 80,
  "followOnCount": 45,
  "rightsIssueCount": 20,
  "convertibleCount": 5
}
```

## Step 3: Test All Endpoints

Verify all five endpoints are working:

```powershell
$headers = @{"X-API-Key" = "dev-key-12345"}
$baseUrl = "http://localhost:5000/api/qliksense"

$endpoints = @{
    "kpis" = "$baseUrl/kpis"
    "deal-type-breakdown" = "$baseUrl/deal-type-breakdown"
    "fees-by-sector" = "$baseUrl/fees-by-sector"
    "deals-by-country" = "$baseUrl/deals-by-country"
    "top-issuers" = "$baseUrl/top-issuers"
}

foreach ($key in $endpoints.Keys) {
    Write-Host "Testing: $key"
    $response = Invoke-RestMethod -Uri $endpoints[$key] -Headers $headers -Method Get
    Write-Host "✓ Success - Returned $($response.Count ?? 1) records"
}
```

---

# Phase 2: Set Up Qlik Sense Connection

## Step 4: Open Qlik Sense

1. Navigate to **Qlik Sense Hub**
   - Typically: `https://your-qlik-server/hub`
2. Click **Create new app** or open existing app
3. Click **Edit** (top right) to enter edit mode

## Step 5: Create Data Connection

1. Click **Data Connections** (in edit mode)
2. Click **+ Create new**
3. Select **REST API** connector
4. Configure:
   - **Name:** `MI_SemanticLayer`
   - **URL:** `http://localhost:5000` (or your API server IP/domain)
   - **Authentication:** Leave as default (we'll add headers in the load script)
5. Click **Create**

---

# Phase 3: Load Data

## Step 6: Add Load Script

In Qlik Sense, click **Edit script** and replace/append the following:

```sql
// ==============================================
// MI Semantic Layer - Data Load Configuration
// ==============================================

/* 
   Configuration Variables
   - Update vApiKey with your actual API key
   - Update vBaseUrl to point to your API server
   - Update vFromDate and vToDate for data filtering
*/

LET vApiKey = 'dev-key-12345';                    // Change in production
LET vBaseUrl = 'http://localhost:5000/api/qliksense';
LET vFromDate = '2023-01-01';
LET vToDate = '2025-12-31';

// ==============================================
// 1. Load Deal KPIs (Summary Statistics)
// ==============================================

KPIs:
LOAD 
    TotalDeals,
    TotalDealSize,
    AverageDealSize,
    TotalFees,
    AverageTotalFeeBps,
    IpoCount,
    FollowOnCount,
    RightsIssueCount,
    ConvertibleCount
FROM '$(vBaseUrl)/kpis?from=$(vFromDate)&to=$(vToDate)'
(json)
WHERE NOT IsNull(TotalDeals)
Header "X-API-Key" $(vApiKey);

// ==============================================
// 2. Load Deal Type Breakdown
// ==============================================

DealTypeBreakdown:
LOAD 
    DealType,
    DealCount,
    TotalDealSize
FROM '$(vBaseUrl)/deal-type-breakdown?from=$(vFromDate)&to=$(vToDate)'
(json)
WHERE NOT IsNull(DealType);

// Create deal type flag for easier filtering
[Deal Type]:
LOAD DISTINCT
    DealType as [Deal Type]
RESIDENT DealTypeBreakdown;

// ==============================================
// 3. Load Fees by Sector
// ==============================================

FeesBySector:
LOAD 
    Sector,
    DealCount,
    TotalDealSize,
    TotalFees
FROM '$(vBaseUrl)/fees-by-sector?from=$(vFromDate)&to=$(vToDate)'
(json)
WHERE NOT IsNull(Sector);

// Create sector dimension for filtering
[Sector]:
LOAD DISTINCT
    Sector as [Sector]
RESIDENT FeesBySector;

// ==============================================
// 4. Load Deals by Country
// ==============================================

DealsByCountry:
LOAD 
    Country,
    DealCount,
    TotalDealSize
FROM '$(vBaseUrl)/deals-by-country?from=$(vFromDate)&to=$(vToDate)'
(json)
WHERE NOT IsNull(Country);

// Create country dimension
[Listing Country]:
LOAD DISTINCT
    Country as [Listing Country]
RESIDENT DealsByCountry;

// ==============================================
// 5. Load Top Issuers
// ==============================================

TopIssuers:
LOAD 
    IssuerName,
    IssuerCountry,
    DealCount,
    TotalDealSize
FROM '$(vBaseUrl)/top-issuers?top=20&from=$(vFromDate)&to=$(vToDate)'
(json)
WHERE NOT IsNull(IssuerName);

// Create issuer dimension
[Issuer]:
LOAD DISTINCT
    IssuerName as [Issuer],
    IssuerCountry as [Issuer Country]
RESIDENT TopIssuers;

// ==============================================
// Data Quality Checks (Optional)
// ==============================================

LET vLoadTime = Now();
TRACE Data load completed at $(vLoadTime);
```

## Step 7: Run Data Load

1. Click **Load data** button (top right)
2. Wait for completion (typically 5-30 seconds)
3. Verify success: You should see "Data loaded successfully" message

---

# Phase 4: Create Visualizations

## Step 8: Create KPI Dashboard

Create a new sheet called "Dashboard" and add these visualizations:

### KPI Card 1: Total Deals

1. Click **+ Add object** → **KPI**
2. Configure:
   - **Title:** Total Deals
   - **Expression:** `=SUM(TotalDeals)`
   - **Data source:** KPIs table

### KPI Card 2: Total Deal Size

1. Click **+ Add object** → **KPI**
2. Configure:
   - **Title:** Total Deal Size
   - **Expression:** `=SUM(TotalDealSize)`
   - **Number format:** 
     - Format type: Currency
     - Symbol: $

### KPI Card 3: Total Fees

1. Click **+ Add object** → **KPI**
2. Configure:
   - **Title:** Total Fees
   - **Expression:** `=SUM(TotalFees)`
   - **Number format:** Currency with $ symbol

## Step 9: Create Analysis Sheets

### Sheet: Deal Type Analysis

1. Create new sheet "Deal Analysis"

2. **Bar Chart - Deal Count by Type**
   - Dimensions: Deal Type
   - Measures: SUM(DealCount)
   - Sort: Descending by DealCount

3. **Bar Chart - Deal Size by Type**
   - Dimensions: Deal Type
   - Measures: SUM(TotalDealSize)
   - Number format: Currency

### Sheet: Sector Analysis

1. Create new sheet "Sector Analysis"

2. **Pie Chart - Fees Distribution**
   - Dimensions: Sector
   - Measures: SUM(TotalFees)
   - Show labels with percentages

3. **Table - Sector Details**
   - Dimensions: Sector
   - Measures:
     - DealCount
     - SUM(TotalDealSize)
     - SUM(TotalFees)
   - Sort by: SUM(TotalFees) Descending

### Sheet: Geographic Analysis

1. Create new sheet "Geographic"

2. **Map - Deals by Country** (if Maps extension available)
   - Location: Listing Country
   - Size: SUM(TotalDealSize)

3. **Table - Country Rankings**
   - Dimensions: Listing Country
   - Measures:
     - SUM(DealCount)
     - SUM(TotalDealSize)

### Sheet: Top Performers

1. Create new sheet "Top Performers"

2. **Horizontal Bar Chart - Top Issuers**
   - Dimensions: Issuer
   - Measures: SUM(TotalDealSize)
   - Limit: Show top 15
   - Sort: Descending

3. **Table - Issuer Details**
   - Dimensions: 
     - Issuer
     - Issuer Country
   - Measures:
     - DealCount
     - SUM(TotalDealSize)

---

# Phase 5: Add Interactivity

## Step 10: Create Filter Pane

1. Create new sheet "Filters"
2. Add **List Box** objects for key dimensions:

### Filter 1: Deal Type Selector

1. Click **+ Add object** → **List Box**
2. Configure:
   - **Dimension:** Deal Type (from DealTypeBreakdown table)
   - **Title:** Filter by Deal Type
   - **Allow multiple selections:** Yes

### Filter 2: Sector Selector

1. Click **+ Add object** → **List Box**
2. Configure:
   - **Dimension:** Sector (from FeesBySector table)
   - **Title:** Filter by Sector
   - **Allow multiple selections:** Yes

### Filter 3: Country Selector

1. Click **+ Add object** → **List Box**
2. Configure:
   - **Dimension:** Listing Country (from DealsByCountry table)
   - **Title:** Filter by Listing Country
   - **Allow multiple selections:** Yes

### Apply Filters to All Sheets

The filters will automatically cascade to all visualizations because they use the same dimensions from the loaded tables.

## Step 11: Add Navigation

1. Click on Dashboard KPI → **Edit** → **Link**
2. Add action:
   - **Trigger:** Click
   - **Target:** Navigate to "Deal Analysis" sheet
3. Repeat for other KPIs linking to relevant analysis sheets

---

# Phase 6: Deploy to Production

## Step 12: Update Production Configuration

### Option A: Update appsettings.json

Edit `SemanticLayer/appsettings.json`:

```json
{
  "Data": {
    "CsvPath": "../primary_capital_market.csv",
    "DbPath": "App_Data/pcm.db"
  },
  "API": {
    "ApiKey": "your-secure-production-api-key-here"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft": "Warning"
    }
  }
}
```

### Option B: Use Environment Variables

```powershell
# On production server
$env:API_KEY = "your-secure-production-api-key-here"
```

## Step 13: Deploy API

```powershell
# Build for production
cd C:\Dev\miselfservice
dotnet build -c Release

# Publish
dotnet publish -c Release -o ./publish

# Move to production server
# Copy ./publish folder to production server

# Run on production server
cd publish
dotnet SemanticLayer.dll --urls "https://0.0.0.0:443;http://0.0.0.0:80"
```

## Step 14: Update Qlik Script with Production URLs

In Qlik Sense app script, update:

```sql
LET vApiKey = 'production-secure-api-key';
LET vBaseUrl = 'https://api.your-domain.com/api/qliksense';
```

## Step 15: Set Up Automated Reload

In **Qlik Sense Admin Console**:

1. Go to **Apps** → Select your app
2. Click **Reload** tab
3. Click **New reload task**
4. Configure:
   - **Name:** MI_SemanticLayer_Reload
   - **Type:** Reload
   - **Time:** Daily at 2:00 AM (off-peak)
5. Save and activate

Alternatively, set via PowerShell:

```powershell
# Create scheduled task (Windows)
$action = New-ScheduledTaskAction -Execute "C:\Program Files\Qlik\Sense\DistributionService\Qlik.Sense.DistributionService.exe" -Argument "qlik.sense.agent reload"
$trigger = New-ScheduledTaskTrigger -Daily -At "2:00 AM"
Register-ScheduledTask -Action $action -Trigger $trigger -TaskName "QlikSenseReload" -Description "Daily refresh of MI Semantic Layer data"
```

---

# Troubleshooting

## Common Issues

### Issue: "Connection refused" or "Unable to connect to server"

**Causes:**
- API server not running
- Wrong URL or port
- Firewall blocking connection

**Solutions:**
```powershell
# Verify API is running
Test-NetConnection -ComputerName localhost -Port 5000

# Check if process is listening
netstat -ano | findstr :5000

# Test from Qlik machine
Invoke-WebRequest -Uri "http://api-server:5000/api/qliksense/kpis" `
  -Headers @{"X-API-Key"="dev-key-12345"}
```

---

### Issue: "401 Unauthorized" or "Invalid API Key"

**Causes:**
- Wrong API key
- API key not set in configuration
- Header name misspelled

**Solutions:**
```powershell
# Verify API key in config
cat SemanticLayer\appsettings.Development.json | Select-String "ApiKey"

# Test with correct key
$headers = @{"X-API-Key" = "dev-key-12345"}
Invoke-RestMethod -Uri "http://localhost:5000/api/qliksense/kpis" -Headers $headers
```

---

### Issue: "404 Not Found" or empty data

**Causes:**
- Incorrect endpoint URL
- Endpoint not implemented
- Data not loaded in database

**Solutions:**
```powershell
# Test all endpoints
$endpoints = @("kpis", "deal-type-breakdown", "fees-by-sector", "deals-by-country", "top-issuers")
foreach ($ep in $endpoints) {
    try {
        $result = Invoke-RestMethod -Uri "http://localhost:5000/api/qliksense/$ep" `
          -Headers @{"X-API-Key"="dev-key-12345"}
        Write-Host "✓ $ep - Success"
    } catch {
        Write-Host "✗ $ep - Error: $($_.Exception.Message)"
    }
}
```

---

### Issue: Qlik Script Errors - "Field not found" or JSON parsing error

**Causes:**
- Field names don't match API response
- Incorrect JSON format
- Data type mismatch

**Solutions:**

1. Check API response format:
```powershell
$response = Invoke-RestMethod -Uri "http://localhost:5000/api/qliksense/kpis" `
  -Headers @{"X-API-Key"="dev-key-12345"}
$response | Get-Member  # Check all properties
```

2. In Qlik script, verify field names match exactly:
```sql
// Correct - uses exact API response field names
LOAD TotalDeals, TotalDealSize, TotalFees FROM ...

// Wrong - field names don't match
LOAD Total_Deals, Total_DealSize FROM ...  // Will cause error
```

---

### Issue: Slow data load or timeout

**Causes:**
- Large data volume
- Slow network
- Database indexes missing
- API server under-resourced

**Solutions:**

1. Add data filtering:
```sql
LET vFromDate = '2024-01-01';  // Load recent data only
LET vToDate = Today();
```

2. Increase timeout in Qlik:
   - Qlik Management Console → System Configuration
   - Increase script timeout to 300-600 seconds

3. Monitor API performance:
```powershell
# Measure response time
$start = Get-Date
$result = Invoke-RestMethod -Uri "http://localhost:5000/api/qliksense/kpis" `
  -Headers @{"X-API-Key"="dev-key-12345"}
$duration = (Get-Date) - $start
Write-Host "Response time: $($duration.TotalSeconds) seconds"
```

---

## Support Resources

| Resource | Link |
|----------|------|
| **Qlik Sense Documentation** | https://help.qlik.com/en-US/sense/latest/ |
| **API Documentation** | See `QLIK_SENSE_INTEGRATION.md` in SemanticLayer |
| **GraphQL API** | Direct endpoint: `/graphql` (no API key required) |

---

## Contact & Support

For issues or questions about the integration:

1. Check the [Troubleshooting](#troubleshooting) section above
2. Review API logs: `SemanticLayer/logs/`
3. Check Qlik Sense logs: Qlik Management Console → Health and Resource
4. Contact your system administrator

---

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2026-03-21 | Initial release - REST API wrapper for GraphQL |
| | | 5 endpoints: KPIs, Deal Types, Fees, Countries, Issuers |
| | | API key authentication |
| | | Full Qlik Sense integration guide |

---

## Additional Resources

- **GraphQL Playground:** `http://localhost:5000/graphql` (development only)
- **API Health Check:** `GET http://localhost:5000/health` (if implemented)
- **Configuration Docs:** See `SemanticLayer/appsettings.json`

---

**Last Updated:** March 21, 2026  
**Maintainer:** MI Self-Service Team
