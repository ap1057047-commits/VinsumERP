using MediatR;
using ERP.Application.DTOs;
using System.Collections.Generic;

public class GetBillPrintDocketDwpQuery
    : IRequest<List<BillPrintDocketDwpDto>>
{
    public string GroupInvNumber { get; set; }
}
