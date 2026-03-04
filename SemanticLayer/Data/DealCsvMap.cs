using CsvHelper.Configuration;
using SemanticLayer.Models;

namespace SemanticLayer.Data;

public sealed class DealCsvMap : ClassMap<Deal>
{
    public DealCsvMap()
    {
        Map(m => m.DealId).Name("deal_id");
        Map(m => m.DealName).Name("deal_name");
        Map(m => m.IssuerName).Name("issuer_name");
        Map(m => m.IssuerCountry).Name("issuer_country");
        Map(m => m.Sector).Name("sector");
        Map(m => m.DealType).Name("deal_type");
        Map(m => m.SecurityType).Name("security_type");
        Map(m => m.Currency).Name("currency");
        Map(m => m.DealSize).Name("deal_size");
        Map(m => m.PricePerShare).Name("price_per_share");
        Map(m => m.SharesOffered).Name("shares_offered");
        Map(m => m.AnnouncementDate).Name("announcement_date").TypeConverterOption.Format("yyyy-MM-dd");
        Map(m => m.LaunchDate).Name("launch_date").TypeConverterOption.Format("yyyy-MM-dd");
        Map(m => m.PricingDate).Name("pricing_date").TypeConverterOption.Format("yyyy-MM-dd");
        Map(m => m.ClosingDate).Name("closing_date").TypeConverterOption.Format("yyyy-MM-dd");
        Map(m => m.LeadLeftBookrunner).Name("lead_left_bookrunner");
        Map(m => m.CoManagers).Name("co_managers");
        Map(m => m.ExchangeOrVenue).Name("exchange_or_venue");
        Map(m => m.ListingCountry).Name("listing_country");
        Map(m => m.DealStatus).Name("deal_status");
        Map(m => m.UnderwritingApprovalStatus).Name("underwriting_approval_status");
        Map(m => m.UnderwritingApprovalDate).Name("underwriting_approval_date").TypeConverterOption.Format("yyyy-MM-dd");
        Map(m => m.UnderwritingCommittee).Name("underwriting_committee");
        Map(m => m.RegulatoryApprovalStatus).Name("regulatory_approval_status");
        Map(m => m.RegulatoryApprovalDate).Name("regulatory_approval_date").TypeConverterOption.Format("yyyy-MM-dd");
        Map(m => m.Regulators).Name("regulators");
        Map(m => m.ProspectusFiled).Name("prospectus_filed").TypeConverter<YesNoBooleanConverter>();
        Map(m => m.ProspectusFilingDate).Name("prospectus_filing_date").TypeConverterOption.Format("yyyy-MM-dd");
        Map(m => m.ListingApprovalStatus).Name("listing_approval_status");
        Map(m => m.ListingApprovalDate).Name("listing_approval_date").TypeConverterOption.Format("yyyy-MM-dd");
        Map(m => m.LockupDays).Name("lockup_days");
        Map(m => m.AllocationPolicy).Name("allocation_policy");
        Map(m => m.GreenshoeOption).Name("greenshoe_option").TypeConverter<YesNoBooleanConverter>();
        Map(m => m.GreenshoePercent).Name("greenshoe_percent");
        Map(m => m.BaseFeeBps).Name("base_fee_bps");
        Map(m => m.UnderwritingFeeBps).Name("underwriting_fee_bps");
        Map(m => m.ManagementFeeBps).Name("management_fee_bps");
        Map(m => m.SellingConcessionBps).Name("selling_concession_bps");
        Map(m => m.ExpenseReimbursement).Name("expense_reimbursement");
        Map(m => m.LegalCounselFee).Name("legal_counsel_fee");
        Map(m => m.AuditFee).Name("audit_fee");
        Map(m => m.ListingFee).Name("listing_fee");
        Map(m => m.RegulatoryFee).Name("regulatory_fee");
        Map(m => m.KickoffToPricingDays).Name("kickoff_to_pricing_days");
        Map(m => m.PricingToCloseDays).Name("pricing_to_close_days");
        Map(m => m.Notes).Name("notes");
    }
}
