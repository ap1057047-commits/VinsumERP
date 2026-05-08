using System.Collections.Generic;

namespace ERP.Application.DTOs;

public sealed class BookingZoneDto
{
    public string Zone { get; set; } = string.Empty;
}

public sealed class BookingReportZoneSummaryRowDto
{
    public string Zone { get; set; } = string.Empty;

    public long TotalDockets { get; set; }

    public long TotalPackages { get; set; }

    public decimal TotalActualWeight { get; set; }

    public decimal TotalAmount { get; set; }
}

public sealed class BookingReportZoneDetailRowDto
{
    public string Zone { get; set; } = string.Empty;

    public string DocketNo { get; set; } = string.Empty;

    public string DocketDate { get; set; } = string.Empty;

    public string Origin { get; set; } = string.Empty;

    public string Destination { get; set; } = string.Empty;

    public int Packages { get; set; }

    public decimal ActualWeight { get; set; }

    public decimal Amount { get; set; }

    public string Status { get; set; } = string.Empty;
}

public sealed class BookingReportZoneResponseDto
{
    public string Zone { get; set; } = string.Empty;

    public string ReportType { get; set; } = string.Empty;

    public IReadOnlyList<BookingReportZoneSummaryRowDto> SummaryRows { get; set; } =
        new List<BookingReportZoneSummaryRowDto>();

    public IReadOnlyList<BookingReportZoneDetailRowDto> DetailRows { get; set; } =
        new List<BookingReportZoneDetailRowDto>();
}

public sealed class BookingReportZoneExportDto
{
    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = "application/vnd.ms-excel";

    public byte[] Content { get; set; } = [];
}

