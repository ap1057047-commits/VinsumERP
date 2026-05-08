using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{ 
    public record DocketBillingQueries(List<long> DocketNumbers) : IRequest<List<DocketBillingResponse>>;
}
