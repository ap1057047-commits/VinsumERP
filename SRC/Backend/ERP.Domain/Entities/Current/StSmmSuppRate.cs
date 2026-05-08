using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class StSmmSuppRate
{
    public decimal? ConsSuppCode { get; set; }

    public string? SuppPanNo { get; set; }

    public string? SuppBranchCode { get; set; }

    public decimal? SuppSrNo { get; set; }

    public decimal? SuppServiceType { get; set; }

    public string? SuppCode { get; set; }

    public string? TypeFromLoc { get; set; }

    public string? FromLoc { get; set; }

    public string? TypeToLoc { get; set; }

    public string? ToLoc { get; set; }

    public string? Uom { get; set; }

    public string? LorryType { get; set; }

    public decimal? WeightSlabFrom { get; set; }

    public decimal? WeightSlabTo { get; set; }

    public decimal? KmSlabFrom { get; set; }

    public decimal? KmSlabTo { get; set; }

    public decimal? Rate { get; set; }

    public DateOnly? ValidFromDate { get; set; }

    public DateOnly? ValidToDate { get; set; }

    public string? CustFlag { get; set; }

    public string? CustBranchCode { get; set; }

    public decimal? CustCode { get; set; }

    public string? RegisNo { get; set; }

    public string? CommFlag { get; set; }

    public string? Commodity { get; set; }

    public string? RouteFlag { get; set; }

    public string? RouteCode { get; set; }

    public string? CneeFlag { get; set; }

    public string? CneeCode { get; set; }

    public string? ApprovalFlag { get; set; }

    public string? ApprovedBy { get; set; }

    public DateOnly? ApprovalDate { get; set; }

    public string? CreatedByBranch { get; set; }

    public string? CreatedByUser { get; set; }

    public DateOnly? CreatedOnDate { get; set; }

    public string? ModifiedByBranch { get; set; }

    public string? ModifiedByUser { get; set; }

    public DateOnly? ModifiedOnDate { get; set; }
}
