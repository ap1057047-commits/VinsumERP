using MediatR;

namespace ERP.Application.Queries
{
    public class GetMonthWiseBillingReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Month { get; set; }

        public GetMonthWiseBillingReportQuery(string month)
        {
            Month = month;
        }
    }

    public class GetBookingReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Month { get; set; }

        public GetBookingReportQuery(string month)
        {
            Month = month;
        }
    }

    public class GetBookingDetailReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Month { get; set; }

        public GetBookingDetailReportQuery(string month)
        {
            Month = month;
        }
    }

    public class GetUnbilledDeliveredReportQuery : IRequest<List<Dictionary<string, object>>>
    {
    }

    public class GetTotalUnbilledReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Month { get; set; }

        public GetTotalUnbilledReportQuery(string month)
        {
            Month = month;
        }
    }
}
