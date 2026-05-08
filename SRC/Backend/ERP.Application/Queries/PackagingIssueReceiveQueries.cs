using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetPackagingIssueCustomersQuery : IRequest<List<CustomerOptionDto>>
    {
    }

    public class GetPackagingIssueInvoicesQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string CustomerId { get; set; }

        public GetPackagingIssueInvoicesQuery(string customerId)
        {
            CustomerId = customerId;
        }
    }

    public class GetPackagingProductDetailsQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Dwbno { get; set; }

        public GetPackagingProductDetailsQuery(string dwbno)
        {
            Dwbno = dwbno;
        }
    }
}
