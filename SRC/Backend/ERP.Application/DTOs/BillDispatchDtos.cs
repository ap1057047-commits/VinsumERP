using System;
using System.Collections.Generic;

namespace ERP.Application.DTOs;

public class BillDispatchBranchDto
{
    public string BranchCode { get; set; } = string.Empty;

    public string BranchName { get; set; } = string.Empty;
}

public class BillDispatchInvoiceDto
{
    public string BillDispatchNo { get; set; } = string.Empty;

    public string InvoiceNo { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public DateTime? InvoiceDate { get; set; }

    public decimal? InvoiceTaxes { get; set; }

    public decimal? TotalInvoiceAmount { get; set; }

    public DateTime? DispatchDate { get; set; }

    public string DispatchBranch { get; set; } = string.Empty;
}

public class BillDispatchDetailsDto
{
    public string BillDispatchNo { get; set; } = string.Empty;

    public string DispatchBranch { get; set; } = string.Empty;

    public DateTime DispatchDate { get; set; }

    public decimal TotalAmount { get; set; }

    public IReadOnlyList<BillDispatchInvoiceDto> Invoices { get; set; } = Array.Empty<BillDispatchInvoiceDto>();
}

