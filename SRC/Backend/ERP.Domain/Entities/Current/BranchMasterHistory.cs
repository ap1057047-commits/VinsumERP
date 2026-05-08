using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BranchMasterHistory
{
    public int? Id { get; set; }

    public int? SerialNo { get; set; }

    public string? BranchCode { get; set; }

    public string? BranchName { get; set; }

    public string? BranchType { get; set; }

    public string? BranchAddress { get; set; }

    public string? BranchCity { get; set; }

    public string? BranchCountry { get; set; }

    public decimal? BranchPinCode { get; set; }

    public string? ContactPerson { get; set; }

    public decimal? MobileNo { get; set; }

    public decimal? BranchFax { get; set; }

    public string? BranchEmail { get; set; }

    public string? ZonalOffice { get; set; }

    public string? RegionalOffice { get; set; }

    public string? AreaOffice { get; set; }

    public string? DocketStartingCode { get; set; }

    public string? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? Gstin { get; set; }

    public string? BranchState { get; set; }

    public string? Zone { get; set; }

    public string? Da { get; set; }

    public string? EWayBillUserId { get; set; }

    public string? EWayBillPassword { get; set; }

    public string? BiometricInstalled { get; set; }

    public int? Companycode { get; set; }

    public string? ReportingmgrEmail { get; set; }

    public string? CctvInstalled { get; set; }

    public string? Division { get; set; }

    public string? NewZone { get; set; }

    public int? DistanceMasterPincode { get; set; }

    public int? BranchIncharge { get; set; }

    public int? ZonalHead { get; set; }

    public string? MahindraZone { get; set; }

    public string? Ill { get; set; }

    public int? BranchId { get; set; }

    public string? Lattitude { get; set; }

    public string? Longitude { get; set; }

    public string? WhArea { get; set; }

    public string? EWayBillUserIdnew { get; set; }

    public string? BaZoneCode { get; set; }

    public int? GstinStateCode { get; set; }

    public int? CompanyId { get; set; }

    public int? OperationalActivityCode { get; set; }
}
