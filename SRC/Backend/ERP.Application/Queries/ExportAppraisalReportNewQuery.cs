using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class ExportAppraisalReportNewQuery : IRequest<ApiResponseDto<List<AppraisalReportNewDto>>>
    {
        public string ReportType { get; set; } = "P";
        public DateTime JoinDate { get; set; }
    }
}
