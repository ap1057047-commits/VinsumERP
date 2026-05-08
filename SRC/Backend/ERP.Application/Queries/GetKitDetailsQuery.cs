using MediatR;
using System.Collections.Generic;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetKitDetailsQuery : IRequest<IEnumerable<KitDetailDto>>
    {
        public string FlowId { get; set; }

        public GetKitDetailsQuery(string flowId)
        {
            FlowId = flowId;
        }
    }
}