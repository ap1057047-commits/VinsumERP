using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmCustomerEmail
{
    public string? Zone { get; set; }

    public int? CrpoCode { get; set; }

    public string? ToEmailId { get; set; }

    public string? ToCcEmail { get; set; }

    public string? ToBccEmail { get; set; }

    public string? Valid { get; set; }

    public DateTime? RunDate { get; set; }
}
