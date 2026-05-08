using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtPartsMaster03Aug2024
{
    public string? Plntcode { get; set; }

    public string? RecordNumber { get; set; }

    public string? PartNumber { get; set; }

    public string? PartDesc { get; set; }

    public string? SupplierCode { get; set; }

    public string? SupplierName { get; set; }

    public string? BoxType { get; set; }

    public string? Length { get; set; }

    public string? Width { get; set; }

    public string? Height { get; set; }

    public decimal? Weight { get; set; }

    public decimal? Qty { get; set; }

    public string? PoNumber { get; set; }

    public string? IncoTerm { get; set; }

    public int? CustomerCode { get; set; }

    public int Id { get; set; }

    public decimal? CbmVolumatic { get; set; }

    public decimal? CbmWeight { get; set; }

    public decimal? ChargeableCbm { get; set; }

    public decimal? CbmPerPart { get; set; }

    public string? IsActive { get; set; }

    public DateOnly? Fromdate { get; set; }

    public DateOnly? Todate { get; set; }

    public DateTime CreateOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public decimal PerPartActWeight { get; set; }

    public decimal? PerPartCbm { get; set; }

    public decimal? PerPartActCbm { get; set; }

    public string? StoredLoc { get; set; }

    public decimal? Rate { get; set; }

    public decimal? PerPartRate { get; set; }

    public decimal? Per100PartRate { get; set; }

    public string? Verified { get; set; }
}
