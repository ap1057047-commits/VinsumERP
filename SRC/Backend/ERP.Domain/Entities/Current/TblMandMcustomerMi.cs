using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TblMandMcustomerMi
{
    public DateOnly? OnDate { get; set; }

    public long? BkgData { get; set; }

    public int? BkgPtlDocketCount { get; set; }

    public long? BkgPtlDocketWeight { get; set; }

    public int? BkgPtlCnorCount { get; set; }

    public int? BkgFtlDocketCount { get; set; }

    public long? BkgFtlDocketWeight { get; set; }

    public int? BkgFtlCnorCount { get; set; }

    public long? DlyData { get; set; }

    public int? DlyPtlDocketCount { get; set; }

    public long? DlyPtlDocketWeight { get; set; }

    public int? DlyPtlCneeCount { get; set; }

    public int? DlyFtlDocketCount { get; set; }

    public long? DlyFtlDocketWeight { get; set; }

    public int? DlyFtlCneeCount { get; set; }

    public int? MisDocketStatus { get; set; }

    public int? TotalUndeliveredDocket { get; set; }

    public int? AtBookingBranch { get; set; }

    public int? Intransit { get; set; }

    public int? InStock { get; set; }

    public int? OutForDelivery { get; set; }

    public int? ConnectivityTracking { get; set; }

    public int? Ct024Hrs { get; set; }

    public int? Ct2448Hrs { get; set; }

    public int? Ct4872Hrs { get; set; }

    public int? Ct7296Hrs { get; set; }

    public int? Ct96Hrs { get; set; }

    public int? InTransitTracking { get; set; }

    public int? It024Hrs { get; set; }

    public int? It2448Hrs { get; set; }

    public int? It4872Hrs { get; set; }

    public int? It7296Hrs { get; set; }

    public int? It96Hrs { get; set; }

    public int? InStockTracking { get; set; }

    public int? Is02Days { get; set; }

    public int? Is25Days { get; set; }

    public int? Is510Days { get; set; }

    public int? Is1020Days { get; set; }

    public int? Is2030Days { get; set; }

    public int? Is30Days { get; set; }

    public int? DrsTracking { get; set; }

    public int? Dt024Hrs { get; set; }

    public int? Dt2448Hrs { get; set; }

    public int? Dt48Hrs { get; set; }

    public int? PendingPodforUpload { get; set; }

    public int? P024Hrs { get; set; }

    public int? P2448Hrs { get; set; }

    public int? P4872Hrs { get; set; }

    public int? P72Hrs { get; set; }

    public int? PendingPodhocopy { get; set; }

    public int? Pho07Days { get; set; }

    public int? Pho715Days { get; set; }

    public int? Pho15Days { get; set; }
}
