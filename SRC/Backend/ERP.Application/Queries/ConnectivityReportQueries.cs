using ERP.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public record GetConnectivityReportZonesQuery(string branchType, string empid) : IRequest<HandlerResult<object>>;

    public record GetConnectivityReportBranchDetailsQuery(ConnectivityReportZoneBranchRequst request) : IRequest<HandlerResult<object>>;

    public record GetConnectivityReportExportQuery(ConnectivityReportExpoertRequst request) : IRequest<HandlerResult<List<ConnectivityReportFeildDto>>>;

}
