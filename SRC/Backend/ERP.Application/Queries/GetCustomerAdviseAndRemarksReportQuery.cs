using ERP.Application.DTOs;
using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries
{
    public class GetCustomerAdviseAndRemarksReportQuery : IRequest<List<CustomerAdviseRemarksReportDto>>
    {
    }
}