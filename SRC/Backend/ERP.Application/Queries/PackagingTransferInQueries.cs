using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetPackagingTransferCustomersQuery : IRequest<List<CustomerOptionDto>>
    {
    }

    public class GetPackagingTransferInvoicesQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string CustomerId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public GetPackagingTransferInvoicesQuery(string customerId, string fromDate, string toDate)
        {
            CustomerId = customerId;
            FromDate = fromDate;
            ToDate = toDate;
        }
    }
}
