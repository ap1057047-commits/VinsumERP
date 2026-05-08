using MediatR;
using ERP.Application.DTOs;
using System.Collections.Generic;

public class GetBillPrintDocketOdQuery 
    : IRequest<List<BillPrintDocketOdDto>>
{
    public string GroupInvNumber { get; set; }
}
