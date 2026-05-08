using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BillDispatch
{
    public string? InvoiceBranch { get; set; }

    public int? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public long? InvoiceNo { get; set; }

    public string? OldBillNo { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public string? InvoiceType { get; set; }

    public string? InvoiceAmount { get; set; }

    public string? InvoiceTaxes { get; set; }

    public decimal? TotalInvoiceAmount { get; set; }

    public string? OutstandingAmount { get; set; }

    public string? DispatchBranch { get; set; }

    public DateOnly? DispatchDate { get; set; }

    public string? Recieve { get; set; }

    public string? BillDispatchNo { get; set; }

    public DateOnly? RecieveDate { get; set; }

    public string? ReceivedBy { get; set; }
}
