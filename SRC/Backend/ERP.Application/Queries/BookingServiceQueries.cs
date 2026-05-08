using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries
{
    public class GetBookingServiceReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string ReportType { get; set; }
        public string[] Origins { get; set; }
        public string[] Destinations { get; set; }
    }
}
