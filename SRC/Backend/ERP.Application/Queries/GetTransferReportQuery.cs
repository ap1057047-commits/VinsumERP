using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetTransferReportQuery : IRequest<List<TransferReportDto>>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class GetIssueReportQuery : IRequest<List<IssueReportDto>>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }
}
