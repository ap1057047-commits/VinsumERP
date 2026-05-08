using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DailyFleetExpense
{
    public int Id { get; set; }

    public int? FleetNo { get; set; }

    public string? VehicleNo { get; set; }

    public DateOnly? ExpenseDate { get; set; }

    public int? Urea { get; set; }

    public int TollCash { get; set; }

    public int TollFasttag { get; set; }

    public int Parking { get; set; }

    public int Permit { get; set; }

    public int Rto { get; set; }

    public int DriverExpense { get; set; }

    public int Fooding { get; set; }

    public int Maintenance { get; set; }

    public int Loading { get; set; }

    public int UnLoading { get; set; }

    public int? Advance { get; set; }

    public int? TotalAdvance { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public int? Deisel { get; set; }

    public string? Remarks { get; set; }

    public string? DieselBranch { get; set; }

    public int? UreaQnty { get; set; }

    public decimal? UreaRate { get; set; }

    public int? DieselQnty { get; set; }

    public long OpeningKm { get; set; }

    public long ClosingKm { get; set; }

    public double? DieselRate { get; set; }

    public int? ExtraAdjustmentAmnt { get; set; }

    public int? CommissionAmnt { get; set; }
}
