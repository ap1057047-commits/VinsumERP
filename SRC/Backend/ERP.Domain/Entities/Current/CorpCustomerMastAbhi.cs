using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CorpCustomerMastAbhi
{
    public string? Branch { get; set; }

    public int? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public int? CorpCustCode { get; set; }

    public string? CorpCustName { get; set; }

    public int? CorpCode { get; set; }
}
