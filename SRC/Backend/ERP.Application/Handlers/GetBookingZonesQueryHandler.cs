using System.Linq;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetBookingZonesQueryHandler : IRequestHandler<GetBookingZonesQuery, IReadOnlyList<BookingZoneDto>>
{
    private readonly ERPContext _context;

    public GetBookingZonesQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<BookingZoneDto>> Handle(
        GetBookingZonesQuery request,
        CancellationToken cancellationToken)
    {
        var zones = await _context.BranchZones
            .Where(z => z.Zone != null && z.Zone.Trim() != string.Empty)
            .Select(z => z.Zone!.Trim().ToUpper())
            .Distinct()
            .OrderBy(z => z)
            .ToListAsync(cancellationToken);

        return zones
            .Select(z => new BookingZoneDto { Zone = z })
            .ToList();
    }
}

