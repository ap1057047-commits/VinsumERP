using MediatR;

namespace ERP.Application.Queries
{
    public class GetChallanTrackingReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public GetChallanTrackingReportQuery(string fromDate, string toDate)
        {
            FromDate = fromDate;
            ToDate = toDate;
        }
    }
}
