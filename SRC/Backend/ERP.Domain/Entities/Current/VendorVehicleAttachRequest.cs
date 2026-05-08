using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VendorVehicleAttachRequest
{
    public int RequestNo { get; set; }

    public int? VendorCode { get; set; }

    public string? VendorName { get; set; }

    public string? VendorType { get; set; }

    public string VendorBillLocation { get; set; } = null!;

    public string? VendorAddress { get; set; }

    public string? VendorAddress1 { get; set; }

    public string? VendorAddress2 { get; set; }

    public string? CityCode { get; set; }

    public string? VendorEmail { get; set; }

    public string? VendorTelephone { get; set; }

    public string? VendorFax { get; set; }

    public string? VendorMobile { get; set; }

    public string? DealingPerson { get; set; }

    public DateOnly? JoinDate { get; set; }

    public DateOnly? CloseDate { get; set; }

    public string? MultiLocService { get; set; }

    public string? PanNo { get; set; }

    public string? AccountNo { get; set; }

    public string? BankName { get; set; }

    public string? AccountholderName { get; set; }

    public string? IfscCode { get; set; }

    public string VehicleNo { get; set; } = null!;

    public string? VehicleOwnerName { get; set; }

    public string? ChasisNo { get; set; }

    public string? OwnerAddress { get; set; }

    public string? EngineNo { get; set; }

    public string? MobileNo { get; set; }

    public string? VehicleModel { get; set; }

    public string? VehicleYear { get; set; }

    public string? ActualCapacity { get; set; }

    public string? CarringCap { get; set; }

    public DateOnly? InsuranceStart { get; set; }

    public DateOnly? InsuranceExpiry { get; set; }

    public string? VehicleSize { get; set; }

    public string? Capacity { get; set; }

    public string? RequestStatus { get; set; }

    public string? VendorExists { get; set; }

    public string? VehicleExists { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? RequestedBranch { get; set; }
}
