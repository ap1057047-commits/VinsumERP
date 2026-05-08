using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Cust5
{
    public string Branch { get; set; } = null!;

    public string CustomerCode { get; set; } = null!;

    public string OldCustomerCode { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public string? Type { get; set; }

    public string PanNumber { get; set; } = null!;

    public string Gstin { get; set; } = null!;

    public string TaxApplicable { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public int PinCode { get; set; }

    public string Country { get; set; } = null!;

    public string Website { get; set; } = null!;

    public string DealingPerson1 { get; set; } = null!;

    public string EMail1 { get; set; } = null!;

    public string LandlineNo1 { get; set; } = null!;

    public string MobileNo1 { get; set; } = null!;

    public string DealingPerson2 { get; set; } = null!;

    public string EMail2 { get; set; } = null!;

    public string? LandlineNo2 { get; set; }

    public string MobileNo2 { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public string CreatedOn { get; set; } = null!;

    public string ModifiedBy { get; set; } = null!;

    public string ModifiedOn { get; set; } = null!;

    public string BillPartyStatus { get; set; } = null!;

    public string RegStatus { get; set; } = null!;

    public byte Cft { get; set; }

    public string FcmFlag { get; set; } = null!;

    public string CorpCustCode { get; set; } = null!;

    public string OutstaningMailFlag { get; set; } = null!;

    public byte CreditDays { get; set; }

    public string BillingBase { get; set; } = null!;

    public string OemFlag { get; set; } = null!;

    public string ControllingBranch { get; set; } = null!;

    public string FirstSufix { get; set; } = null!;

    public string SecondSufix { get; set; } = null!;

    public string RoundFlag { get; set; } = null!;
}
