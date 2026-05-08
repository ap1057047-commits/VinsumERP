using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MstPkgCustomerHistory
{
    public int? Id { get; set; }

    public string? Branch { get; set; }

    public int? CustomerCode { get; set; }

    public int? OldCustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? Type { get; set; }

    public string? PanNumber { get; set; }

    public string? Gstin { get; set; }

    public string? TaxApplicable { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public decimal? PinCode { get; set; }

    public string? Country { get; set; }

    public string? Website { get; set; }

    public string? DealingPerson1 { get; set; }

    public string? EMail1 { get; set; }

    public decimal? LandlineNo1 { get; set; }

    public decimal? MobileNo1 { get; set; }

    public string? DealingPerson2 { get; set; }

    public string? EMail2 { get; set; }

    public decimal? LandlineNo2 { get; set; }

    public decimal? MobileNo2 { get; set; }

    public string? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? BillPartyStatus { get; set; }

    public string? RegStatus { get; set; }

    public decimal? Cft { get; set; }

    public string? FcmFlag { get; set; }

    public int? CorpCustCode { get; set; }

    public string? OutstaningMailFlag { get; set; }

    public int? CreditDays { get; set; }

    public string? BillingBase { get; set; }

    public string? OemFlag { get; set; }

    public string? ControllingBranch { get; set; }

    public string? FirstSufix { get; set; }

    public string? SecondSufix { get; set; }

    public string? RoundFlag { get; set; }

    public string? VendorCodeNew { get; set; }

    public int? KamEmplid { get; set; }

    public int? SalesPersonEmplid { get; set; }

    public int? ManagerEmplid { get; set; }

    public string? DrsAllowFlag { get; set; }

    public decimal? MonthlyContractedValue { get; set; }

    public decimal? MonthlyPotentialValue { get; set; }

    public int? CompanyId { get; set; }

    public string? VndrCode { get; set; }

    public string? BillingType { get; set; }
}
