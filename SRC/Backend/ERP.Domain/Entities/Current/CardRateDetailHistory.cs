using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CardRateDetailHistory
{
    public int CardRouteId { get; set; }

    public int CardMasterId { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }
}
