using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MisPendingPod
{
    public decimal Id { get; set; }

    public DateTime? ProcessDate { get; set; }

    public int? _01Days { get; set; }

    public int? _23Days { get; set; }

    public int? _415Days { get; set; }

    public int? _15Days { get; set; }

    public int? TotalPod { get; set; }
}
