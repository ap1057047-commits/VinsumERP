using ERP.Application.DTOs;
using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries
{
    public class GetDailyBusinessReportQuery : IRequest<DailyBusinessReportResponse>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FinYear { get; set; }
        public string Category { get; set; }
        public string Branch { get; set; }
        public string Zone { get; set; }
    }

    public class GetReportBranchesQuery : IRequest<List<BranchOption>>
    {
    }

    public class GetReportFinYearsQuery : IRequest<List<FinYearOption>>
    {
    }

    public class GetReportZonesQuery : IRequest<List<ZoneOption>>
    {
    }
}
