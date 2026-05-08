using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetPackagingCustomersQuery : IRequest<List<CustomerOptionDto>>
    {
    }

    public class GetPackagingInvoicesQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string CustomerId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public GetPackagingInvoicesQuery(string customerId, string fromDate, string toDate)
        {
            CustomerId = customerId;
            FromDate = fromDate;
            ToDate = toDate;
        }
    }
}
