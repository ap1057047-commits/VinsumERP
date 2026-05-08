using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetEntryHistory
{
    public int FleetNo { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public DateOnly? FleetDate { get; set; }

    public string? FleetType { get; set; }

    public string? VehicleNo { get; set; }

    public string? DriverName { get; set; }

    public int? DriverId { get; set; }

    public string? DriverNo { get; set; }

    public int? TotalAdvance { get; set; }

    public int? Advance { get; set; }

    public int? Balance { get; set; }

    public int? FleetWeight { get; set; }

    public int? StartingKm { get; set; }

    public int? ClosingKm { get; set; }

    public string? Via1 { get; set; }

    public string? Via2 { get; set; }

    public string? Via3 { get; set; }

    public string? Via4 { get; set; }

    public string? Via5 { get; set; }

    public string? Via6 { get; set; }

    public string? Via7 { get; set; }

    public string? Via8 { get; set; }

    public string? Via9 { get; set; }

    public string? Via10 { get; set; }

    public string? FleetStatus { get; set; }

    public string? Remark { get; set; }

    public string? ClosingRemark { get; set; }

    public int? TotalDed { get; set; }

    public int? TotalInc { get; set; }

    public int? LorryHire { get; set; }

    public string? ReceivedBy { get; set; }

    public DateOnly? Closedate { get; set; }

    public string? Closebranch { get; set; }

    public string? PayInfo { get; set; }

    public int? Printno { get; set; }

    public string? SealNo { get; set; }

    public int? WeighbridgeWeight { get; set; }

    public string? RouteNo { get; set; }

    public decimal? AdvDieselRate { get; set; }

    public decimal? AdvDieselQty { get; set; }

    public decimal? AdvanceDiesel { get; set; }

    public decimal? Urea { get; set; }

    public int? Toll { get; set; }

    public int? Tollfastag { get; set; }

    public int? Parking { get; set; }

    public int? Permit { get; set; }

    public int? Rto { get; set; }

    public int? DriverExpense { get; set; }

    public int? Loading { get; set; }

    public int? Unloading { get; set; }

    public int? Diesel { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? CloseBy { get; set; }

    public DateTime? CloseDateOn { get; set; }

    public int? MarketRate { get; set; }

    public int? Maintenance { get; set; }

    public int? Fooding { get; set; }

    public string? FinalCloseStatus { get; set; }

    public string? FinalCloseBy { get; set; }

    public DateTime? FinalCloseDate { get; set; }

    public string? RunnedKm { get; set; }

    public DateTime? FleetStartDateTime { get; set; }

    public string? FinalCloseRemarks { get; set; }

    public int? KantaWeight { get; set; }

    public string? KantaSlipPath { get; set; }

    public int? UploadBy { get; set; }

    public DateTime? UploadOn { get; set; }

    public string? PayMode { get; set; }

    public double? FrightAmt { get; set; }
}
