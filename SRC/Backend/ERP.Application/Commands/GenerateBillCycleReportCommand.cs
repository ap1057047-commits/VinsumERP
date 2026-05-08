using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class GenerateBillCycleReportCommand : IRequest<BillCycleReportResponse>
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public bool ExportToExcel { get; set; }
    }
}
