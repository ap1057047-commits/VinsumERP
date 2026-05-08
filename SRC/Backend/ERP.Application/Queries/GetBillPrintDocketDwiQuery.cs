using MediatR;
using ERP.Application.DTOs;
using System.Collections.Generic;

public class GetBillPrintDocketDwiQuery 
    : IRequest<List<BillPrintDocketDwiDto>>
{
    public string GroupInvNumber { get; set; }
}
