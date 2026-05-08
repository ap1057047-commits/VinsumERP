using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class GenerateBillCycleKybReportCommand
        : IRequest<BillCycleKybReportResponse>
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Zone { get; set; } = string.Empty;
        public string UserBranch { get; set; } = string.Empty; // from JWT / context
        public bool ExportToExcel { get; set; }
    }
}
