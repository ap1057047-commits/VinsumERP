using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RfqParam
{
    public decimal? MaintenanceCharges { get; set; }

    public decimal? AdditionalCharges { get; set; }

    public decimal? FuelSurcharge { get; set; }

    public decimal? AirwaybillCharge { get; set; }

    public decimal? CollectionCharge { get; set; }

    public decimal? DeliveryCharge { get; set; }

    public decimal? GreenTax { get; set; }

    public decimal? StatisticalCharges { get; set; }

    public decimal? CftRoad { get; set; }

    public decimal? CftAir { get; set; }

    public decimal? CftTrain { get; set; }

    public decimal? MinChargeWtAir { get; set; }

    public decimal? MinChargeWtTrain { get; set; }

    public decimal? MinChargeWtRoad { get; set; }

    public decimal? LoadUnloadChargeTrain { get; set; }

    public decimal? LoadUnloadChargeAir { get; set; }

    public decimal? LoadUnloadChargeRoad { get; set; }

    public decimal? RovCharges { get; set; }

    public decimal? CreditTerm { get; set; }

    public decimal? MathdiCharge { get; set; }
}
