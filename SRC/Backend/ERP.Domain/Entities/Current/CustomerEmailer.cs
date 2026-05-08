using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerEmailer
{
    public string? CustomerName { get; set; }

    public string? Emailid { get; set; }

    public string? Status { get; set; }
}
