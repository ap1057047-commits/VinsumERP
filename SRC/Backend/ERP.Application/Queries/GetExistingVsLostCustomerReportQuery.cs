using ERP.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public record GetExistingVsLostCustomerReportQuery(DateTime FromDate, DateTime ToDate, string ReportType) : IRequest<List<ExistingVsLostCustomerDto>>;
}
