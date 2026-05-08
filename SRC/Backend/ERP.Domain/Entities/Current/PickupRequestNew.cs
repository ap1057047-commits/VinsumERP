using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PickupRequestNew
{
    public int Id { get; set; }

    public string? PickupId { get; set; }

    public string? FromLocation { get; set; }

    public string? ToLocation { get; set; }

    public string? PickupLocation { get; set; }

    public string? DeliveryLocation { get; set; }

    public string? PickupType { get; set; }

    public string? NoOfVehicle { get; set; }

    public DateTime? RequiredDate { get; set; }

    public string? ContactPerson { get; set; }

    public string? ContactNo { get; set; }

    public string? EmailId { get; set; }

    public string? Remarks { get; set; }

    public string? PickupRefNo { get; set; }

    public string? PickupStatus { get; set; }
}
