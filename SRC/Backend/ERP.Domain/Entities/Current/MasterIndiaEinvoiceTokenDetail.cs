using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MasterIndiaEinvoiceTokenDetail
{
    public int Id { get; set; }

    public string? AppKey { get; set; }

    public string? AccessToken { get; set; }

    public DateTime? TokenDateTime { get; set; }

    public int? ExpireIn { get; set; }

    public string? TokenType { get; set; }
}
