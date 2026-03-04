using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SemanticLayer.Models;

public class Deal
{
    [Key]
    [MaxLength(64)]
    public string DealId { get; set; } = string.Empty;

    [MaxLength(256)]
    public string DealName { get; set; } = string.Empty;

    [MaxLength(256)]
    public string IssuerName { get; set; } = string.Empty;

    [MaxLength(64)]
    public string IssuerCountry { get; set; } = string.Empty;

    [MaxLength(64)]
    public string Sector { get; set; } = string.Empty;

    [MaxLength(64)]
    public string DealType { get; set; } = string.Empty;

    [MaxLength(64)]
    public string SecurityType { get; set; } = string.Empty;

    [MaxLength(16)]
    public string Currency { get; set; } = string.Empty;

    public decimal DealSize { get; set; }
    public decimal PricePerShare { get; set; }
    public decimal SharesOffered { get; set; }

    public DateTime AnnouncementDate { get; set; }
    public DateTime LaunchDate { get; set; }
    public DateTime PricingDate { get; set; }
    public DateTime ClosingDate { get; set; }

    [MaxLength(256)]
    public string LeadLeftBookrunner { get; set; } = string.Empty;

    [MaxLength(512)]
    public string CoManagers { get; set; } = string.Empty;

    [MaxLength(128)]
    public string ExchangeOrVenue { get; set; } = string.Empty;

    [MaxLength(64)]
    public string ListingCountry { get; set; } = string.Empty;

    [MaxLength(64)]
    public string DealStatus { get; set; } = string.Empty;

    [MaxLength(64)]
    public string UnderwritingApprovalStatus { get; set; } = string.Empty;

    public DateTime UnderwritingApprovalDate { get; set; }

    [MaxLength(128)]
    public string UnderwritingCommittee { get; set; } = string.Empty;

    [MaxLength(64)]
    public string RegulatoryApprovalStatus { get; set; } = string.Empty;

    public DateTime RegulatoryApprovalDate { get; set; }

    [MaxLength(256)]
    public string Regulators { get; set; } = string.Empty;

    public bool ProspectusFiled { get; set; }
    public DateTime? ProspectusFilingDate { get; set; }

    [MaxLength(64)]
    public string ListingApprovalStatus { get; set; } = string.Empty;

    public DateTime ListingApprovalDate { get; set; }

    public int LockupDays { get; set; }

    [MaxLength(64)]
    public string AllocationPolicy { get; set; } = string.Empty;

    public bool GreenshoeOption { get; set; }
    public decimal GreenshoePercent { get; set; }

    public decimal BaseFeeBps { get; set; }
    public decimal UnderwritingFeeBps { get; set; }
    public decimal ManagementFeeBps { get; set; }
    public decimal SellingConcessionBps { get; set; }

    public decimal ExpenseReimbursement { get; set; }
    public decimal LegalCounselFee { get; set; }
    public decimal AuditFee { get; set; }
    public decimal ListingFee { get; set; }
    public decimal RegulatoryFee { get; set; }

    public int KickoffToPricingDays { get; set; }
    public int PricingToCloseDays { get; set; }

    [MaxLength(512)]
    public string Notes { get; set; } = string.Empty;

    [NotMapped]
    public decimal TotalFeeBps => BaseFeeBps + UnderwritingFeeBps + ManagementFeeBps + SellingConcessionBps;
}
