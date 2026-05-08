using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinSupplierLocation
{
    public string SupplierId { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public string? Address { get; set; }

    public string? Address2 { get; set; }

    public string? City { get; set; }

    public string? Pincode { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public string? ContactPerson { get; set; }

    public string? Phone1 { get; set; }

    public string? Phone2 { get; set; }

    public string? Fax { get; set; }

    public string Mobile1 { get; set; } = null!;

    public string? Mobile2 { get; set; }

    public string? EmailId { get; set; }

    public string? LocationRegistration { get; set; }

    public string? ActiveStatus { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateOnly EntryDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateOnly? UpdateDate { get; set; }

    public string SupplierType { get; set; } = null!;
}
