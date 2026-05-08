using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MarutiDlyCityCode
{
    public long Id { get; set; }

    public string? Zone { get; set; }

    public string? SourceWarehouse { get; set; }

    public string? DestinationCity { get; set; }

    public string? CityCode { get; set; }

    public string? DestinationState { get; set; }

    public long? DistancKms { get; set; }

    public string? FuelType { get; set; }

    public string? Isactive { get; set; }
}
