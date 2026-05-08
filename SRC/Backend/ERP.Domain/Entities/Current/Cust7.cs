using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Cust7
{
    public short Id { get; set; }

    public string Branch { get; set; } = null!;

    public string? CustomerCode { get; set; }

    public string OldCustomerCode { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string PanNumber { get; set; } = null!;

    public string Gstin { get; set; } = null!;

    public string TaxApplicable { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public int PinCode { get; set; }

    public string Country { get; set; } = null!;

    public string? Website { get; set; }

    public string DealingPerson1 { get; set; } = null!;

    public string EMail1 { get; set; } = null!;

    public long LandlineNo1 { get; set; }

    public long MobileNo1 { get; set; }

    public string? DealingPerson2 { get; set; }

    public string? EMail2 { get; set; }

    public string LandlineNo2 { get; set; } = null!;

    public string MobileNo2 { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public short CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string ModifiedBy { get; set; } = null!;

    public string ModifiedOn { get; set; } = null!;

    public string BillPartyStatus { get; set; } = null!;

    public string RegStatus { get; set; } = null!;

    public byte Cft { get; set; }

    public string FcmFlag { get; set; } = null!;

    public string? CorpCustCode { get; set; }

    public string OutstaningMailFlag { get; set; } = null!;

    public byte CreditDays { get; set; }

    public string BillingBase { get; set; } = null!;

    public string OemFlag { get; set; } = null!;

    public string ControllingBranch { get; set; } = null!;

    public string FirstSufix { get; set; } = null!;

    public string SecondSufix { get; set; } = null!;

    public string RoundFlag { get; set; } = null!;

    public string VendorCodeNew { get; set; } = null!;
}
