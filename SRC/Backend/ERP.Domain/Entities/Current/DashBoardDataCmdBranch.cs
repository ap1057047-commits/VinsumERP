using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DashBoardDataCmdBranch
{
    public string? BranchCode { get; set; }

    public long? OutStanding30 { get; set; }

    public long? OutStanding30to60 { get; set; }

    public long? OutStanding60to90 { get; set; }

    public long? OutStanding90to120 { get; set; }

    public long? OutStanding120 { get; set; }

    public int? DlyStockDockets0to30 { get; set; }

    public int? DlyStockDockets30to60 { get; set; }

    public int? DlyStockDockets60to90 { get; set; }

    public int? DlyStockDockets90to120 { get; set; }

    public int? DlyStockDockets120 { get; set; }

    public int? PoduploadPending0to5 { get; set; }

    public int? PoduploadPending5to10 { get; set; }

    public int? PoduploadPending10to15 { get; set; }

    public int? PoduploadPending15to20 { get; set; }

    public int? PoduploadPending20 { get; set; }

    public int? Drspending0to5 { get; set; }

    public int? Drspending5to10 { get; set; }

    public int? Drspending10to15 { get; set; }

    public int? Drspending15to20 { get; set; }

    public int? Drspending20 { get; set; }

    public int? IncommingChallanPending0to5 { get; set; }

    public int? IncommingChallanPending5to10 { get; set; }

    public int? IncommingChallanPending10to15 { get; set; }

    public int? IncommingChallanPending15to20 { get; set; }

    public int? IncommingChallanPending20 { get; set; }

    public int? DepsPending { get; set; }

    public int? DepsClosed { get; set; }

    public int? DocketDelayEntry0to24 { get; set; }

    public int? DocketDelayEntry24 { get; set; }

    public int? DocketDelayEntry { get; set; }

    public int? UnBilled0to15 { get; set; }

    public int? UnBilled15to30 { get; set; }

    public int? UnBilled30to60 { get; set; }

    public int? UnBilled60 { get; set; }

    public int? UnSubmitted0to15 { get; set; }

    public int? UnSubmitted15to30 { get; set; }

    public int? UnSubmitted30to60 { get; set; }

    public int? UnSubmitted60 { get; set; }

    public DateTime? LastProcessDate { get; set; }
}
