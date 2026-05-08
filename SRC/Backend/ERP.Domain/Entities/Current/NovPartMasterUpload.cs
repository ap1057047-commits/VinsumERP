using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class NovPartMasterUpload
{
    public string? Plntcode { get; set; }

    public string? Plant { get; set; }

    public string? RecordNumber { get; set; }

    public string? PartNumber { get; set; }

    public string? PartDesc { get; set; }

    public string? SupplierCode { get; set; }

    public string? SupplierName { get; set; }

    public string? BoxType { get; set; }

    public decimal? Length { get; set; }

    public decimal? Width { get; set; }

    public decimal? Height { get; set; }

    public decimal? Weight { get; set; }

    public decimal? Qty { get; set; }

    public string? CbmPerValue { get; set; }

    public string? StoreLocation { get; set; }

    public string? PoNumber { get; set; }

    public string? IncoTerm { get; set; }

    public string? UpdatedBy { get; set; }

    public DateOnly? StatusUpdatedDate { get; set; }

    public string? CustomerCode { get; set; }
}
