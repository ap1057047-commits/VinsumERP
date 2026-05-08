using MediatR;
using ERP.Application.DTOs;
using System.Collections.Generic;

public class GetBillFlowActionListQuery
    : IRequest<List<BillFlowActionListDto>>
{
    public string FromDate { get; set; }
    public string ToDate { get; set; }
}
