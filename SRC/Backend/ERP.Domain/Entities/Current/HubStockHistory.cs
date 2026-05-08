using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class HubStockHistory
{
    public string? Location { get; set; }

    public string? StockType { get; set; }

    public long? Dwbno { get; set; }

    public DateTime? InDate { get; set; }

    public TimeOnly? InTime { get; set; }

    public DateTime? OutDate { get; set; }

    public TimeOnly? OutTime { get; set; }

    public int? OutManifest { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryOn { get; set; }

    public string? MovedBy { get; set; }

    public DateTime? MovedOn { get; set; }

    public long? BookedPcs { get; set; }

    public decimal? BookedWeight { get; set; }

    public long? ModifiedPcs { get; set; }

    public decimal? ModifiedWeight { get; set; }

    public long? DispatchedPcs { get; set; }

    public decimal? DispatchedWeight { get; set; }

    public int? InManifest { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? ClnExistsFlag { get; set; }

    public string? Rackid { get; set; }

    public string? Palletid { get; set; }
}
