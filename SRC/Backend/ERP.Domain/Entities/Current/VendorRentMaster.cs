using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VendorRentMaster
{
    public decimal Id { get; set; }

    public string? BranchCode { get; set; }

    public string? BranchName { get; set; }

    public string? OwnerName { get; set; }

    public string? PanNo { get; set; }

    public string? Address { get; set; }

    public long? MobileNo { get; set; }

    public string? Gstin { get; set; }

    public string? LeasingCategory { get; set; }

    public string? Status { get; set; }

    public string? BankName { get; set; }

    public string? BankAccountNo { get; set; }

    public string? Ifsccode { get; set; }

    public string? VendorType { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public bool? IsDeleted { get; set; }
}
