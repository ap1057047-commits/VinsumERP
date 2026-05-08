using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AppUserLogin
{
    public string? UserEmail { get; set; }

    public string? UserPassword { get; set; }

    public string? UserName { get; set; }
}
