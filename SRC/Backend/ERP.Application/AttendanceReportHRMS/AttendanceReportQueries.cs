using MediatR;
using System.Collections.Generic;

namespace ERP.Application.AttendanceReportHRMS
{
    public class GetBusinessUnitsQuery : IRequest<List<BusinessUnitDto>>
    {
        public string DivCode { get; set; }

        public GetBusinessUnitsQuery(string divCode)
        {
            DivCode = divCode;
        }
    }

    public class GetZonesQuery : IRequest<List<ZoneDto>>
    {
        public string DivCode { get; set; }

        public GetZonesQuery(string divCode)
        {
            DivCode = divCode;
        }
    }

    public class GetBranchesByZoneQuery : IRequest<List<BranchDto>>
    {
        public string DivCode { get; set; }
        public string ZoneCode { get; set; }

        public GetBranchesByZoneQuery(string divCode, string zoneCode)
        {
            DivCode = divCode;
            ZoneCode = zoneCode;
        }
    }

    public class GetAttendanceReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string DivCode { get; set; }
        public string ZoneCode { get; set; }
        public string BranchCode { get; set; } // Can be "ALL"
        public string WhCode { get; set; }     // Can be "ALL" - note: from original code, 'drpWHCode'
        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public GetAttendanceReportQuery(string divCode, string zoneCode, string branchCode, string whCode, string fromDate, string toDate)
        {
            DivCode = divCode;
            ZoneCode = zoneCode;
            BranchCode = branchCode;
            WhCode = whCode;
            FromDate = fromDate;
            ToDate = toDate;
        }
    }
}
