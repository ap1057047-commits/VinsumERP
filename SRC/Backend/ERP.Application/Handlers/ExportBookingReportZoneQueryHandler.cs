using System;
using System.Data;
using System.Text;
using ERP.Application.DTOs;
using ERP.Application.Handlers.Internals;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class ExportBookingReportZoneQueryHandler
    : IRequestHandler<ExportBookingReportZoneQuery, BookingReportZoneExportDto>
{
    private const string SummaryType = "SUMMARY";
    private const string DetailType = "DETAIL";

    private readonly ERPContext _context;

    public ExportBookingReportZoneQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<BookingReportZoneExportDto> Handle(
        ExportBookingReportZoneQuery request,
        CancellationToken cancellationToken)
    {
        var reportType = NormalizeReportType(request.ReportType);

        var zoneParameter = new SqlParameter("@Zone", SqlDbType.VarChar, 50)
        {
            Value = string.IsNullOrWhiteSpace(request.Zone) ? DBNull.Value : request.Zone!.Trim()
        };

        if (reportType == SummaryType)
        {
            var rows = await _context.Database
                .SqlQueryRaw<BookingReportZoneSummaryRowDto>(
                    BookingReportZoneSql.GetSummarySql(),
                    zoneParameter)
                .ToListAsync(cancellationToken);

            var csv = BuildSummaryCsv(rows);
            return BuildExportResult(csv, request.Zone, "summary");
        }
        else
        {
            var rows = await _context.Database
                .SqlQueryRaw<BookingReportZoneDetailRowDto>(
                    BookingReportZoneSql.GetDetailSql(limitRows: false),
                    zoneParameter)
                .ToListAsync(cancellationToken);

            var csv = BuildDetailCsv(rows);
            return BuildExportResult(csv, request.Zone, "detail");
        }
    }

    private static BookingReportZoneExportDto BuildExportResult(
        string csv,
        string? zone,
        string suffix)
    {
        var sanitizedZone = string.IsNullOrWhiteSpace(zone) ? "ALL" : zone.Trim().Replace(' ', '_');
        var fileName = $"BookingReportZone_{sanitizedZone}_{suffix}_{DateTime.Now:yyyyMMddHHmmss}.xls";

        return new BookingReportZoneExportDto
        {
            FileName = fileName,
            Content = Encoding.UTF8.GetBytes(csv),
            ContentType = "application/vnd.ms-excel"
        };
    }

    private static string BuildSummaryCsv(IEnumerable<BookingReportZoneSummaryRowDto> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Zone,Total Dockets,Total Packages,Total Actual Weight,Total Amount");

        foreach (var row in rows)
        {
            builder.AppendLine(
                $"{Escape(row.Zone)}," +
                $"{row.TotalDockets}," +
                $"{row.TotalPackages}," +
                $"{row.TotalActualWeight:F2}," +
                $"{row.TotalAmount:F2}");
        }

        return builder.ToString();
    }

    private static string BuildDetailCsv(IEnumerable<BookingReportZoneDetailRowDto> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Zone,Docket No,Docket Date,Origin,Destination,Packages,Actual Weight,Amount,Status");

        foreach (var row in rows)
        {
            builder.AppendLine(
                $"{Escape(row.Zone)}," +
                $"{Escape(row.DocketNo)}," +
                $"{Escape(row.DocketDate)}," +
                $"{Escape(row.Origin)}," +
                $"{Escape(row.Destination)}," +
                $"{row.Packages}," +
                $"{row.ActualWeight:F2}," +
                $"{row.Amount:F2}," +
                $"{Escape(row.Status)}");
        }

        return builder.ToString();
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var needsQuotes = value.Contains(',') || value.Contains('"') || value.Contains('\n');
        var sanitized = value.Replace("\"", "\"\"");

        return needsQuotes ? $"\"{sanitized}\"" : sanitized;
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

