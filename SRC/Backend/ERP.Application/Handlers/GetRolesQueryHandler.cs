using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, ApiResponseDto<List<RoleDto>>>
    {
        private readonly ERPContext _context;

        public GetRolesQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<RoleDto>>> Handle(
            GetRolesQuery request,
            CancellationToken cancellationToken)
        {
            var sql = """
            SELECT 
                CAST(role_id AS varchar(20)) AS RoleId,
                role_name AS RoleName
            FROM menu_role
            ORDER BY role_id
        """;

            var data = await _context.Database
                .SqlQueryRaw<RoleDto>(sql)
                .ToListAsync(cancellationToken);

            return new ApiResponseDto<List<RoleDto>>
            {
                Success = true,
                Data = data
            };
        }
    }
}
