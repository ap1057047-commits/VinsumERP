using MediatR;

namespace ERP.Application.Queries
{
    public record GetZoneWiseCustomerPerformanceQuery(
        string FromDate,
        string ToDate
    ) : IRequest<List<Dictionary<string, object>>>;
}
