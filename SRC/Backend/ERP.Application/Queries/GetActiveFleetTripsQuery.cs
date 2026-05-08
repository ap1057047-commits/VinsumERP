using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetActiveFleetTripsQuery : IRequest<IEnumerable<ActiveFleetTripDto>>
    {
    }
}