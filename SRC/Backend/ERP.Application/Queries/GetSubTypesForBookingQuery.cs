using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetSubTypesForBookingQuery : IRequest<List<string>>
    {
        public BookingFilterType FilterType { get; set; }
    }
}