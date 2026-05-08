using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetDaywiseConnectivityDataQuery : IRequest<DaywiseConnectivityResponse>
    {
        public DaywiseConnectivityRequest Request { get; set; }
    }
}
