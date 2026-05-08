using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class GenerateAwbDocketReportCommand : IRequest<AwbDocketReportResponse>
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Branch { get; set; } = string.Empty; // empty means ALL
        public bool ExportToExcel { get; set; } = false;
    }
}
