using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FastagProvider
{
    public int ProviderId { get; set; }

    public string ProviderName { get; set; } = null!;

    public string IsActive { get; set; } = null!;
}
