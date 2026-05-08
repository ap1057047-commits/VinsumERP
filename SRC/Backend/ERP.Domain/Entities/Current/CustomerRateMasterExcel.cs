using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerRateMasterExcel
{
    public double? Srno { get; set; }

    public string? CustomerName { get; set; }

    public double? CustomerCode { get; set; }

    public string? AgrementPeriod { get; set; }

    public string? AgrementToPeriod { get; set; }

    public double? CreditLimit { get; set; }

    public string? FuelHike { get; set; }

    public string? Origin { get; set; }

    public string? OriginCode { get; set; }

    public string? Destination { get; set; }

    public string? DestinationCode { get; set; }

    public double? RateAir { get; set; }

    public double? TransitTimeInculdingBkgDlyAir { get; set; }

    public double? RateRoad { get; set; }

    public double? TataAc { get; set; }

    public string? RateRail { get; set; }

    public string? TransitTimeExcludingBkgDlyRail { get; set; }

    public string? ExpressRatePerKg { get; set; }

    public string? TransitTimeExpExcuding { get; set; }

    public string? FuelSerChrg { get; set; }

    public double? Fov { get; set; }

    public double? StaticalChrg { get; set; }

    public string? AirWAyBIllChrg { get; set; }

    public string? WarehousingChrg { get; set; }

    public string? InventoryChrgAfter15Days { get; set; }

    public string? EmptyBinChrg { get; set; }

    public string? HandlingChrgPerBoxLoading { get; set; }

    public string? HandlingChargePerBoxUnloading { get; set; }

    public string? Loading { get; set; }

    public string? Unloading { get; set; }

    public string? SinglePacketAbove500Kg { get; set; }

    public double? PickupChrgRoad { get; set; }

    public double? PickupChrgTrain { get; set; }

    public double? PickupChrgAir { get; set; }

    public double? DeliveryChrgRoad { get; set; }

    public double? DeliveryChrgRail { get; set; }

    public double? DeliveryChrgAir { get; set; }

    public string? SpecialTaxiChrg { get; set; }

    public double? GreenTax { get; set; }

    public double? TopayChrg { get; set; }

    public double? CodDaccChrg { get; set; }

    public string? MinimumWeightChrgExpress { get; set; }

    public double? MinimumWeightChrgRoad { get; set; }

    public double? MinimumWeightChrgAir { get; set; }

    public double? MinimumWeightChrgRail { get; set; }

    public double? CftChrgRoad { get; set; }

    public string? CftChrgRail { get; set; }

    public string? CftChrgAir { get; set; }

    public string? SingleBoxWeightMaximumRoad { get; set; }

    public string? SingleBoxWeightMaximumAir { get; set; }

    public string? SingleBoxWeightMaximumRail { get; set; }

    public string? LorryHaltingChrg { get; set; }

    public string? DeliveryDelayChrg { get; set; }

    public string? HowMayDaysWarehouseFacility { get; set; }

    public string? OdaChrgPerKg { get; set; }

    public string? OdaChrg25PerKm { get; set; }

    public string? Remarks { get; set; }
}
