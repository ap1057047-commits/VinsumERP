using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmPincodeMaster
{
    public string Id { get; set; } = null!;

    public string? AreaName { get; set; }

    public string? CityCode { get; set; }

    public string? PickupBranchCode { get; set; }

    public string? DeliveryBranchCode { get; set; }

    public double? PinCode { get; set; }

    public string? OdaLocation { get; set; }

    public string? States { get; set; }

    public string? PostOfficeName { get; set; }

    public string? DistrictsName { get; set; }

    public string? CityName { get; set; }

    public string? State { get; set; }

    public string Isactive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
