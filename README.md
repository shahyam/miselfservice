# MI Self-Service Semantic Layer

## Overview
This workspace contains a small semantic layer over primary capital markets data. The data is stored in a CSV file, seeded into a local SQLite database at startup, and exposed through a GraphQL API suitable for self-service reporting tools.

## Components
- primary_capital_market.csv
  - Sample dataset with deal, underwriting, fee, and regulatory fields.
- SemanticLayer (ASP.NET Core / .NET 10)
  - GraphQL API (HotChocolate) with paging, filtering, and sorting.
  - EF Core with SQLite as the semantic layer storage.
  - CSV seeding on startup so the API is ready without manual imports.
- Solution files
  - miselfservice.sln (legacy)
  - miselfservice.slnx (new format)

## Semantic Layer Structure
The semantic layer is organized into three parts:
1) Model
   - SemanticLayer/Models/Deal.cs
   - Represents the business entity used for reporting.
   - Includes a derived field: TotalFeeBps.
2) Data Access
   - SemanticLayer/Data/DealsDbContext.cs: EF Core context.
   - SemanticLayer/Data/DealCsvMap.cs: CSV column mapping.
   - SemanticLayer/Data/YesNoBooleanConverter.cs: CSV boolean parsing.
   - SemanticLayer/Data/DealSeeder.cs: Loads CSV into SQLite on startup.
3) GraphQL API
   - SemanticLayer/GraphQL/Query.cs
  - Exposes detail-level deals plus governed summaries and KPIs.
  - Common filters: date range (pricing date), currency, sector, and country.
  - Aggregations: deal type breakdown, fees by sector, and top issuers.

## Configuration
The API reads paths from appsettings.json:
- Data:CsvPath (default: ../primary_capital_market.csv)
- Data:DbPath (default: App_Data/pcm.db)

## Run
From the repo root:
- dotnet run --project SemanticLayer
- GraphQL endpoint: http://localhost:5000/graphql

## Power BI Desktop (M-only)
Use the M function in [PowerBIConnector/MIConnector.pq](PowerBIConnector/MIConnector.pq) without installing the SDK.

1) Power BI Desktop -> Get Data -> Blank Query
2) Advanced Editor -> paste the contents of [PowerBIConnector/MIConnector.pq](PowerBIConnector/MIConnector.pq)
3) Rename that query to `MIConnectorFunction`
4) Create another Blank Query and use:
```
let
  Nav = MIConnectorFunction("http://localhost:5156/graphql"),
  Deals = Nav{[Name="Deals"]}[Data]
in
  Deals
```
You can swap `Deals` for `DealKpis`, `DealTypeBreakdown`, `FeesBySector`, `DealsByListingCountry`, or `TopIssuers`.

## Example Query
```
query {
  deals(first: 5, where: { issuerCountry: { eq: "USA" } }, order: { pricingDate: DESC }) {
    totalCount
    nodes {
      dealId
      dealName
      dealSize
      pricingDate
      totalFeeBps
    }
  }
}
```

## Semantic Queries
Deal KPIs with filters:
```
query {
  dealKpis(from: "2026-02-01T00:00:00Z", to: "2026-03-10T00:00:00Z", currency: "USD") {
    totalDeals
    totalDealSize
    averageDealSize
    totalFees
    averageTotalFeeBps
    ipoCount
  }
}
```

Fees by sector:
```
query {
  feesBySector(currency: "USD") {
    sector
    dealCount
    totalDealSize
    totalFees
  }
}
```

Top issuers by deal size:
```
query {
  topIssuers(top: 5) {
    issuerName
    issuerCountry
    dealCount
    totalDealSize
  }
}
```

## Notes
- Target framework is net10.0; this requires a .NET 10 SDK (preview). If you want .NET 8 LTS, update the project file and NuGet packages accordingly.
