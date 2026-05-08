using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries;

public record GetBookingZonesQuery() : IRequest<IReadOnlyList<BookingZoneDto>>;

public record GetBookingReportZoneQuery(string? Zone, string? ReportType)
    : IRequest<BookingReportZoneResponseDto>;

public record ExportBookingReportZoneQuery(string? Zone, string? ReportType)
    : IRequest<BookingReportZoneExportDto>;








