using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetRolesQuery() : IRequest<ApiResponseDto<List<RoleDto>>>;
}
