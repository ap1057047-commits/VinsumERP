using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{

    public record GetBillDashboardQuery() : IRequest<ApiResponseDto<List<BillDashboardTableDto>>>;
}
