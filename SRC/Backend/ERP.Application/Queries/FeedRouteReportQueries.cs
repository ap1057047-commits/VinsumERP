using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetFeedRouteReportDataQuery : IRequest<FeedRouteReportResponse>
    {
        public string VehicleNo { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class CheckFeedRouteTcsQuery : IRequest<FeedRouteTcsCheckResponse>
    {
        public string TcsNo { get; set; }
    }
}
