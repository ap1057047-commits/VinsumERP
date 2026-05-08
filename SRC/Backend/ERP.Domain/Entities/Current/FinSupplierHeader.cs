using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinSupplierHeader
{
    public string SupplierType { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public string SupplierId { get; set; } = null!;

    public string SupplierName { get; set; } = null!;

    public DateOnly AssociationDate { get; set; }

    public string ActiveState { get; set; } = null!;

    public string? PanNo { get; set; }

    public string? GstNo { get; set; }

    public string? StaxNo { get; set; }

    public string? AdhaarNo { get; set; }

    public string? CompanyType { get; set; }

    public string TdsReference { get; set; } = null!;

    public string EntryBy { get; set; } = null!;

    public DateOnly EntryDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateOnly? UpdatedDate { get; set; }

    public string SupplierCatagory { get; set; } = null!;

    public string? AccountNo { get; set; }

    public string? IfscCode { get; set; }

    public string? BankName { get; set; }

    public string? Remarks { get; set; }

    public int? SupplierCode { get; set; }

    public int? CompanyId { get; set; }
}
