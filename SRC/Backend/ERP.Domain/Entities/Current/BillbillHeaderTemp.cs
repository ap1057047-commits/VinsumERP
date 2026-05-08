using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BillbillHeaderTemp
{
    public string? Branch { get; set; }

    public string? GroupInvNumber { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public decimal? BillAmount { get; set; }

    public decimal? InvAmount { get; set; }

    public decimal? Tax3 { get; set; }

    public decimal? TotalAmount { get; set; }
}
