using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VendorMasterHistory
{
    public int? Id { get; set; }

    public string? VendorName { get; set; }

    public string? VendorType { get; set; }

    public string? VendorBillLocation { get; set; }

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

    public DateOnly? CreateDate { get; set; }

    public DateOnly? AuditDate { get; set; }

    public string? MultiLocService { get; set; }

    public string? PanNo { get; set; }

    public string? IsActive { get; set; }

    public string? AccountNo { get; set; }

    public string? BankName { get; set; }

    public string? AccountHolderName { get; set; }

    public string? IfscCode { get; set; }

    public DateOnly? ModifiedDate { get; set; }

    public string? CreatedBy { get; set; }

    public int? VendorCode { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CompanyId { get; set; }
}
