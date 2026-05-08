using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class ExportMonthWiseReportCommand : IRequest<MonthWiseBillAmountExportResponse>
    {
        public string ReportType { get; set; }
        public string Month { get; set; }

        public ExportMonthWiseReportCommand(string reportType, string month)
        {
            ReportType = reportType;
            Month = month;
        }
    }
}
