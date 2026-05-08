using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries;

public record GetCCPTaxInvoiceQuery(string InvoiceNo, string BillType = "FTL") : IRequest<CCPTaxInvoiceDto?>;

