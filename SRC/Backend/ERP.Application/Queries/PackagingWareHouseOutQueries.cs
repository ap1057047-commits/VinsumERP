using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetPackagingFromCustomersQuery : IRequest<List<CustomerOptionDto>>
    {
    }

    public class GetPackagingToCustomersQuery : IRequest<List<CustomerOptionDto>>
    {
        public string FromCustomer { get; set; }

        public GetPackagingToCustomersQuery(string fromCustomer)
        {
            FromCustomer = fromCustomer;
        }
    }

    public class GetPartsQuery : IRequest<List<PartOptionDto>>
    {
        public string FromCustomer { get; set; }
        public string ToCustomer { get; set; }

        public GetPartsQuery(string fromCustomer, string toCustomer)
        {
            FromCustomer = fromCustomer;
            ToCustomer = toCustomer;
        }
    }

    public class GetPackagingKitDetailsQuery : IRequest<List<KitDetailDto>>
    {
        public string FlowId { get; set; }

        public GetPackagingKitDetailsQuery(string flowId)
        {
            FlowId = flowId;
        }
    }

    public class CheckStockQuery : IRequest<StockCheckDto>
    {
        public string FromCustomer { get; set; }
        public string FlowId { get; set; }

        public CheckStockQuery(string fromCustomer, string flowId)
        {
            FromCustomer = fromCustomer;
            FlowId = flowId;
        }
    }
}
