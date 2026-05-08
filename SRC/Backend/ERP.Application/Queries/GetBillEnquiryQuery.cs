using MediatR;
using ERP.Application.DTOs;
using System.Collections.Generic;

public class GetBillEnquiryQuery : IRequest<List<BillEnquiryResultDto>>
{
    public string BillNo { get; set; }
}
