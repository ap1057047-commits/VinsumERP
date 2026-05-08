using MediatR;

namespace ERP.Application.Queries
{
    public class GetPaymentZonesQuery : IRequest<List<string>>
    {
    }

    public class GetPaymentBranchesQuery : IRequest<List<Dictionary<string, string>>>
    {
        public string Zone { get; set; }

        public GetPaymentBranchesQuery(string zone)
        {
            Zone = zone;
        }
    }

    public class GetPendingPaymentsQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Zone { get; set; }
        public string Branch { get; set; }
        public string From { get; set; }
        public string To { get; set; }

        public GetPendingPaymentsQuery(string zone, string branch, string from, string to)
        {
            Zone = zone;
            Branch = branch;
            From = from;
            To = to;
        }
    }

    public class GetPaymentReportQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Zone { get; set; }
        public string Branch { get; set; }
        public string From { get; set; }
        public string To { get; set; }

        public GetPaymentReportQuery(string zone, string branch, string from, string to)
        {
            Zone = zone;
            Branch = branch;
            From = from;
            To = to;
        }
    }
}
