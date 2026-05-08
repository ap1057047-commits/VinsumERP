using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmExpBasisMast
{
    public int ExpId { get; set; }

    public string ExpBasis { get; set; } = null!;

    public string? Valid { get; set; }

    public string? AudUser { get; set; }

    public DateOnly? AudDate { get; set; }
}
