using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PrimaryKeyTable
{
    public decimal Id { get; set; }

    public string Pkid { get; set; } = null!;

    public string? TransferFlag { get; set; }

    public DateTime? TransferDate { get; set; }
}
