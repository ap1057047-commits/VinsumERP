using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class ExportAppraisalReportQuery : IRequest<ApiResponseDto<List<AppraisalReportDto>>>
    {
    }
}
