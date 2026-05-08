using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmiSchedule
{
    public int Id { get; set; }

    public string? EmiDesc { get; set; }

    public decimal? EmiAmt { get; set; }

    public string? EmiDay { get; set; }

    public string? Remark { get; set; }
}
