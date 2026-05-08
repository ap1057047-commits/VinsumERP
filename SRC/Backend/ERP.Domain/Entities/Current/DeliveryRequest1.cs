using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DeliveryRequest1
{
    public int Id { get; set; }

    public int? Dwbno { get; set; }

    public DateTime? DwbDate { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public DateTime? DeliveryTime { get; set; }

    public decimal? Actualweight { get; set; }

    public string? Remarks { get; set; }

    public string? Priority { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
