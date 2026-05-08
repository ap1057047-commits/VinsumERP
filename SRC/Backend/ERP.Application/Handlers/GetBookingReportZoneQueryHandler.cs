using System;
using System.Data;
using ERP.Application.DTOs;
using ERP.Application.Handlers.Internals;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetBookingReportZoneQueryHandler
    : IRequestHandler<GetBookingReportZoneQuery, BookingReportZoneResponseDto>
{
    private const string SummaryType = "SUMMARY";
    private const string DetailType = "DETAIL";

    private readonly ERPContext _context;

    public GetBookingReportZoneQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<BookingReportZoneResponseDto> Handle(
        GetBookingReportZoneQuery request,
        CancellationToken cancellationToken)
    {
        var reportType = NormalizeReportType(request.ReportType);

        var zoneParameter = new SqlParameter("@Zone", SqlDbType.VarChar, 50)
        {
            Value = string.IsNullOrWhiteSpace(request.Zone) ? DBNull.Value : request.Zone!.Trim()
        };

        if (reportType == SummaryType)
        {
            var summaryRows = await _context.Database
                .SqlQueryRaw<BookingReportZoneSummaryRowDto>(
                    BookingReportZoneSql.GetSummarySql(),
                    zoneParameter)
                .ToListAsync(cancellationToken);

            return new BookingReportZoneResponseDto
            {
                Zone = request.Zone?.Trim() ?? string.Empty,
                ReportType = SummaryType,
                SummaryRows = summaryRows,
                DetailRows = Array.Empty<BookingReportZoneDetailRowDto>()
            };
        }

        var detailRows = await _context.Database
            .SqlQueryRaw<BookingReportZoneDetailRowDto>(
                BookingReportZoneSql.GetDetailSql(limitRows: true),
                zoneParameter)
            .ToListAsync(cancellationToken);

        return new BookingReportZoneResponseDto
        {
            Zone = request.Zone?.Trim() ?? string.Empty,
            ReportType = DetailType,
            SummaryRows = Array.Empty<BookingReportZoneSummaryRowDto>(),
            DetailRows = detailRows
        };
    }

    private static string NormalizeReportType(string? reportType)
    {
        if (string.IsNullOrWhiteSpace(reportType))
        {
            return SummaryType;
        }

        var normalized = reportType.Trim().ToUpperInvariant();
        return normalized switch
        {
            SummaryType => SummaryType,
            DetailType => DetailType,
            _ => SummaryType
        };
    }
}

