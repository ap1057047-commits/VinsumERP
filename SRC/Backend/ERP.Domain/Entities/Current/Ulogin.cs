using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Ulogin
{
    public string UserId { get; set; } = null!;

    public string Password { get; set; } = null!;
}
