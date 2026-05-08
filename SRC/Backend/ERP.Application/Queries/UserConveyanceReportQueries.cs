using ERP.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public record GetUserConveyanceReportEportQuery(UserConveyanceReportExportRequst request) : IRequest<HandlerResult<DataTable>>;
}
