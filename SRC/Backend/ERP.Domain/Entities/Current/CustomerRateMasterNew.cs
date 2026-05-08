using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerRateMasterNew
{
    public string ContractNo { get; set; } = null!;

    public int CustomerCode { get; set; }

    public string FromBranch { get; set; } = null!;

    public string ToBranch { get; set; } = null!;

    public string Mode { get; set; } = null!;

    public string ChargeType { get; set; } = null!;

    public decimal? MinimumWeight { get; set; }

    public decimal? Rate { get; set; }

    public int? Freight { get; set; }

    public int? Fuel { get; set; }

    public int? Dkt { get; set; }

    public int? Wb { get; set; }

    public int? Pickup { get; set; }

    public int? Delivery { get; set; }

    public int? OdaPickup { get; set; }

    public int? OdaDelivery { get; set; }

    public decimal? RovFovPer { get; set; }

    public int? ToPay { get; set; }

    public int? Cod { get; set; }

    public int? Dacc { get; set; }

    public int? Minimun { get; set; }

    public decimal? Cft { get; set; }

    public int? Loading { get; set; }

    public int? Unloading { get; set; }

    public int? Mathadi { get; set; }

    public decimal? Hamali { get; set; }

    public int? EmptyReversal { get; set; }

    public int? EmptyLocalReversal { get; set; }

    public decimal? Wh { get; set; }

    public int? Misc { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }

    public string? ModifyBy { get; set; }

    public DateOnly? ModifyOn { get; set; }

    public int? TatHrs { get; set; }

    public string? VehicleType { get; set; }
}
