(endpoint as text) as table =>
let
    Deals = (endpointInner as text) as table =>
        let
            query = "query { deals(first: 200) { nodes { dealId dealName issuerName issuerCountry sector dealType securityType currency dealSize pricePerShare sharesOffered announcementDate launchDate pricingDate closingDate leadLeftBookrunner coManagers exchangeOrVenue listingCountry dealStatus underwritingApprovalStatus underwritingApprovalDate underwritingCommittee regulatoryApprovalStatus regulatoryApprovalDate regulators prospectusFiled prospectusFilingDate listingApprovalStatus listingApprovalDate lockupDays allocationPolicy greenshoeOption greenshoePercent baseFeeBps underwritingFeeBps managementFeeBps sellingConcessionBps expenseReimbursement legalCounselFee auditFee listingFee regulatoryFee kickoffToPricingDays pricingToCloseDays notes totalFeeBps } } }",
            data = GraphQLRequest(endpointInner, query, null),
            nodes = data[deals][nodes],
            table = Table.FromRecords(nodes)
        in
            table,

    DealKpis = (endpointInner as text) as table =>
        let
            query = "query { dealKpis { totalDeals totalDealSize averageDealSize totalFees averageTotalFeeBps ipoCount followOnCount rightsIssueCount convertibleCount } }",
            data = GraphQLRequest(endpointInner, query, null),
            record = data[dealKpis],
            table = Table.FromRecords({record})
        in
            table,

    DealTypeBreakdown = (endpointInner as text) as table =>
        let
            query = "query { dealTypeBreakdown { dealType dealCount totalDealSize } }",
            data = GraphQLRequest(endpointInner, query, null),
            nodes = data[dealTypeBreakdown],
            table = Table.FromRecords(nodes)
        in
            table,

    FeesBySector = (endpointInner as text) as table =>
        let
            query = "query { feesBySector { sector dealCount totalDealSize totalFees } }",
            data = GraphQLRequest(endpointInner, query, null),
            nodes = data[feesBySector],
            table = Table.FromRecords(nodes)
        in
            table,

    DealsByListingCountry = (endpointInner as text) as table =>
        let
            query = "query { dealsByListingCountry { country dealCount totalDealSize } }",
            data = GraphQLRequest(endpointInner, query, null),
            nodes = data[dealsByListingCountry],
            table = Table.FromRecords(nodes)
        in
            table,

    TopIssuers = (endpointInner as text) as table =>
        let
            query = "query { topIssuers(top: 10) { issuerName issuerCountry dealCount totalDealSize } }",
            data = GraphQLRequest(endpointInner, query, null),
            nodes = data[topIssuers],
            table = Table.FromRecords(nodes)
        in
            table,

    GraphQLRequest = (endpointInner as text, query as text, variables as nullable record) as record =>
        let
            body = if variables = null then [query = query] else [query = query, variables = variables],
            content = Json.FromValue(body),
            response = Json.Document(Web.Contents(endpointInner, [Headers = [#"Content-Type" = "application/json"], Content = content])),
            hasErrors = Record.HasFields(response, "errors"),
            data = if hasErrors then error Error.Record("GraphQL", "GraphQL error", response[errors]) else response[data]
        in
            data,

    nav = #table(
        {"Name", "Data", "ItemKind", "ItemName", "IsLeaf"},
        {
            {"Deals", Deals(endpoint), "Table", "Table", true},
            {"DealKpis", DealKpis(endpoint), "Table", "Table", true},
            {"DealTypeBreakdown", DealTypeBreakdown(endpoint), "Table", "Table", true},
            {"FeesBySector", FeesBySector(endpoint), "Table", "Table", true},
            {"DealsByListingCountry", DealsByListingCountry(endpoint), "Table", "Table", true},
            {"TopIssuers", TopIssuers(endpoint), "Table", "Table", true}
        }
    )
in
    nav
