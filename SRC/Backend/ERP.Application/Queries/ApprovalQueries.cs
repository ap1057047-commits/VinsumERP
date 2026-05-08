using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries
{
    public class GetApprovalReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class GetPendingApprovalsQuery : IRequest<List<Dictionary<string, object>>>
    {
    }
}
