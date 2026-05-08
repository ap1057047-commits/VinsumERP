using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Emp
{
    public int Id { get; set; }

    public string? UserCode { get; set; }

    public string? UserName { get; set; }

    public string? EmailId { get; set; }

    public string? MobileNo { get; set; }
}
