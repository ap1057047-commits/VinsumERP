using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetBillDispatchByNumberQueryHandler : IRequestHandler<GetBillDispatchByNumberQuery, BillDispatchDetailsDto?>
{
    private readonly ERPContext _context;

    public GetBillDispatchByNumberQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<BillDispatchDetailsDto?> Handle(GetBillDispatchByNumberQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.BillDispatchNo))
        {
            return null;
        }

        var dispatchNoParam = new SqlParameter("@BillDispatchNo", request.BillDispatchNo.Trim());

        const string invoiceSql = @"
SELECT 
    DispatchBranch = dispatch_branch,
    DispatchDate = CAST(dispatch_date AS datetime),
    BillDispatchNo = bill_dispatch_no,
    InvoiceNo = CAST(invoice_no AS varchar(30)),
    CustomerName = ISNULL(customer_name, ''),
    InvoiceDate = CAST(invoice_date AS datetime),
    InvoiceTaxes = TRY_CAST(invoice_taxes AS decimal(18, 2)),
    TotalInvoiceAmount = TRY_CAST(total_invoice_amount AS decimal(18, 2))
FROM bill_dispatch
WHERE bill_dispatch_no = @BillDispatchNo
ORDER BY invoice_no";

        var invoiceRows = await _context.Database
            .SqlQueryRaw<BillDispatchInvoiceDbModel>(invoiceSql, dispatchNoParam)
            .ToListAsync(cancellationToken);

        if (invoiceRows.Count == 0)
        {
            return null;
        }

        var first = invoiceRows.First();
        var totalAmount = invoiceRows.Sum(row => row.TotalInvoiceAmount ?? 0m);

        var invoiceDtos = invoiceRows.Select(row => new BillDispatchInvoiceDto
        {
            BillDispatchNo = row.BillDispatchNo ?? string.Empty,
            InvoiceNo = row.InvoiceNo ?? string.Empty,
            CustomerName = row.CustomerName ?? string.Empty,
            InvoiceDate = row.InvoiceDate,
            InvoiceTaxes = row.InvoiceTaxes,
            TotalInvoiceAmount = row.TotalInvoiceAmount,
            DispatchDate = row.DispatchDate,
            DispatchBranch = row.DispatchBranch ?? string.Empty
        }).ToList();

        return new BillDispatchDetailsDto
        {
            BillDispatchNo = first.BillDispatchNo ?? request.BillDispatchNo,
            DispatchBranch = first.DispatchBranch ?? string.Empty,
            DispatchDate = first.DispatchDate?.Date ?? DateTime.MinValue,
            TotalAmount = totalAmount,
            Invoices = invoiceDtos
        };
    }

    private sealed class BillDispatchInvoiceDbModel
    {
        public string? DispatchBranch { get; set; }

        public DateTime? DispatchDate { get; set; }

        public string? BillDispatchNo { get; set; }

        public string? InvoiceNo { get; set; }

        public string? CustomerName { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public decimal? InvoiceTaxes { get; set; }

        public decimal? TotalInvoiceAmount { get; set; }
    }
}

