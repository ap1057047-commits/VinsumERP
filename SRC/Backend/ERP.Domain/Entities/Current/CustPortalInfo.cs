using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustPortalInfo
{
    public double? Id { get; set; }

    public string? Branch { get; set; }

    public double? CustomerCode { get; set; }

    public double? OldCustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? Type { get; set; }

    public string? PanNumber { get; set; }

    public string? Gstin { get; set; }

    public string? TaxApplicable { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public double? PinCode { get; set; }

    public string? Country { get; set; }

    public string? Website { get; set; }

    public string? DealingPerson1 { get; set; }

    public string? EMail1 { get; set; }

    public string? LandlineNo1 { get; set; }

    public string? MobileNo1 { get; set; }

    public string? DealingPerson2 { get; set; }

    public string? EMail2 { get; set; }

    public string? LandlineNo2 { get; set; }

    public string? MobileNo2 { get; set; }

    public string? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? BillPartyStatus { get; set; }

    public string RegStatus { get; set; } = null!;

    public double? Cft { get; set; }

    public int? UniqueKey { get; set; }

    public string? CrpoCustCode { get; set; }

    public string? MobImei { get; set; }

    public byte[]? EmpImage { get; set; }

    public string? CrpoCustEmail { get; set; }

    public string? AxpressMailid { get; set; }

    public string? TrackingFlag { get; set; }
}
