using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetRoleMenusQuery(string RoleId) : IRequest<ApiResponseDto<List<RoleMenuDto>>>;
}
