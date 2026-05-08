using MediatR;
using System.Data;

namespace ERP.Application.Queries
{
    public record GetCmdSirReportQuery(string ReportType) : IRequest<DataTable>;
}
