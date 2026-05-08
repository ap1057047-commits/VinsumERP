using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class IssueRequestHeader
{
    public int RequestNo { get; set; }

    public int? FromCustomer { get; set; }

    public int? ToCustomer { get; set; }

    public DateOnly? OnDate { get; set; }

    public string? ReferenceNo { get; set; }

    public DateTime? CreatedOn { get; set; }
}
