using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PartsMasterMurmu
{
    public string? Plntcode { get; set; }

    public string? RecordNumber { get; set; }

    public string? PartNumber { get; set; }

    public string? PartDesc { get; set; }

    public string? SupplierCode { get; set; }

    public string? SupplierName { get; set; }

    public string? BoxType { get; set; }

    public double? Length { get; set; }

    public double? Width { get; set; }

    public double? Height { get; set; }

    public double? Weight { get; set; }

    public double? Qty { get; set; }

    public double? PoNumber { get; set; }

    public string? IncoTerm { get; set; }

    public double? CustomerCode { get; set; }

    public double? Id { get; set; }

    public double? CbmVolumatic { get; set; }

    public double? CbmWeight { get; set; }

    public double? ChargeableCbm { get; set; }

    public double? CbmPerPart { get; set; }

    public string? IsActive { get; set; }

    public string? Fromdate { get; set; }

    public DateTime? Todate { get; set; }

    public DateTime? CreateOn { get; set; }

    public string? CreatedBy { get; set; }

    public string? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public string? ModifiedOn { get; set; }

    public double? PerPartActWeight { get; set; }

    public double? PerPartCbm { get; set; }

    public double? PerPartActCbm { get; set; }

    public string? StoredLoc { get; set; }

    public double? Rate { get; set; }

    public double? PerPartRate { get; set; }

    public double? Per100PartRate { get; set; }
}
