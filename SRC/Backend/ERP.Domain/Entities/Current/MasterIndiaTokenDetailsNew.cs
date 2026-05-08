using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MasterIndiaTokenDetailsNew
{
    public string AppKey { get; set; } = null!;

    public string AccessToken { get; set; } = null!;

    public DateTime TokenDateTime { get; set; }

    public int Id { get; set; }
}
