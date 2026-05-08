using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class LiveChange
{
    public int Id { get; set; }

    public string? LoginId { get; set; }

    public string? Description { get; set; }

    public string? Module { get; set; }

    public string? Filename { get; set; }

    public DateTime? UpdatedDate { get; set; }
}
