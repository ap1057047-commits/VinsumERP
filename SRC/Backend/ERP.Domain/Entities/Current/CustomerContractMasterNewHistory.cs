using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerContractMasterNewHistory
{
    public int SrNo { get; set; }

    public string ContractNo { get; set; } = null!;

    public DateOnly? ValidFromDate { get; set; }

    public DateOnly? ValidToDate { get; set; }

    public string? Applicable { get; set; }

    public int? CustomerCode { get; set; }

    public decimal? DieselRate { get; set; }

    public string? Remarks { get; set; }

    public string? FilePath { get; set; }

    public string? ImageName { get; set; }

    public string? FileType { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }

    public int? CreditDays { get; set; }

    public int? DemurrageFreeDays { get; set; }

    public string? LoadingUnloadingScope { get; set; }

    public string? SalesPersonCodeName { get; set; }

    public string? WarehouseService { get; set; }

    public string? DieselHikeClause { get; set; }

    public string? PickupCharge { get; set; }

    public string? DeliveryCharge { get; set; }

    public string? Fov { get; set; }

    public string? FuelCharge { get; set; }

    public string? UnionCharge { get; set; }

    public decimal? CftKg { get; set; }

    public string? DocketCharge { get; set; }

    public string? AirwayBill { get; set; }

    public string? GreenTax { get; set; }

    public string? MinimumWeight { get; set; }
}
