using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries.BrnConnectivityData
{
    public class GetBrnConnectivityReportQuery : IRequest<System.Data.DataTable>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public string OZone { get; set; }
        public string DZone { get; set; }

        public List<string> OBranches { get; set; }
        public List<string> DBranches { get; set; }
    }
}
