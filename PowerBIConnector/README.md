# MI GraphQL Power BI Connector

This connector lets Power BI query the MI GraphQL API and expose curated tables for self-service reporting.

## What it exposes
- Deals (detail-level)
- DealKpis (summary metrics)
- DealTypeBreakdown
- FeesBySector
- DealsByListingCountry
- TopIssuers

## Configure
The connector prompts for a GraphQL endpoint URL. Example:
- http://localhost:5156/graphql

## Build
This is a Power Query custom connector. To build a .mez:
1) Install the Power Query SDK in VS Code.
2) Create a new connector project, then replace the generated .pq file with MIConnector.pq.
3) Copy icon files named:
   - MIConnector16.png, MIConnector20.png, MIConnector24.png, MIConnector32.png
   - MIConnector40.png, MIConnector48.png, MIConnector64.png
4) Build the project to produce a .mez file.

If you want, I can add icons and a ready-to-build Power Query SDK project structure.
