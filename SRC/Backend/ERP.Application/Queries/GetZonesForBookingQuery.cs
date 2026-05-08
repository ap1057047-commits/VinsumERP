using MediatR;

namespace ERP.Application.Queries
{
    public class GetZonesForBookingQuery : IRequest<List<string>>
    {
    }
}