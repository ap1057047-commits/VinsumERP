using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetManifestReportQuery : IRequest<IEnumerable<ManifestReportDto>>
    {
        public DateTime FromDate { get; }
        public DateTime ToDate { get; }
        public List<string> BranchCodes { get; }

        // 'P' for Pickup, 'D' for Delivery
        public string ReportType { get; }

        public GetManifestReportQuery(DateTime fromDate, DateTime toDate, List<string> branchCodes, string reportType)
        {
            FromDate = fromDate;
            ToDate = toDate;
            BranchCodes = branchCodes ?? new List<string>();
            ReportType = reportType;
        }
    }
}