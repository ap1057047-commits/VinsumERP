using MediatR;
using ERP.Application.DTOs;
using System.Collections.Generic;

public class GetBillPrintPaymentQuery
    : IRequest<List<BillPrintPaymentDto>>
{
    public string GroupInvNumber { get; set; }
}
