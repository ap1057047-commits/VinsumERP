using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustPortalMenu
{
    public string? LoginId { get; set; }

    public string? FormUrl { get; set; }

    public string? MenuStatus { get; set; }

    public DateTime? CreateOn { get; set; }

    public string? CreatedBy { get; set; }

    public string? MenuDisplayName { get; set; }

    public int? Srno { get; set; }
}
