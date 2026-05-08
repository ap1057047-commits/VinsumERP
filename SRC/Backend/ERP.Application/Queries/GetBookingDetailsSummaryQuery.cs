using MediatR;
using ERP.Application.DTOs.BookingDetails;
using System.Collections.Generic;

namespace ERP.Application.Queries.BookingDetails
{
    public class GetBookingDetailsSummaryQuery 
        : IRequest<List<BookingDetailsSummaryDto>>
    {
    }
}
