using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetRoleMenusQueryHandler : IRequestHandler<GetRoleMenusQuery, ApiResponseDto<List<RoleMenuDto>>>
    {
        private readonly ERPContext _context;

        public GetRoleMenusQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<RoleMenuDto>>> Handle(GetRoleMenusQuery request, CancellationToken cancellationToken)
        {
            var sql = """
                SELECT 
                    a.mainMenu,
                    a.subMenu,
                    a.FormName,
                    CAST(a.menu_no AS varchar(20)) AS MenuNo,
                    CASE 
                        WHEN role1.role_id IS NULL THEN 'NotAssigned'
                        ELSE 'Assigned'
                    END AS RoleAssign
                FROM (
                    SELECT 
                        a.Menu_Display_Name AS mainMenu,
                        b.Menu_Display_Name AS subMenu,
                        c.Menu_Display_Name AS FormName,
                        c.menu_no
                    FROM menu_mast a
                    JOIN menu_mast b 
                        ON a.main_menu = b.main_menu
                       AND a.sub_menu = 0
                       AND b.sub_menu > 0
                       AND b.sub_menu_child = 0
                    JOIN menu_mast c
                        ON a.main_menu = c.main_menu
                       AND b.main_menu = c.main_menu
                       AND b.sub_menu = c.sub_menu
                       AND c.sub_menu_child > 0
                ) a
                LEFT JOIN role_detail role1
                    ON a.menu_no = role1.menu_id
                   AND role1.role_id = @roleId
                ORDER BY RoleAssign, mainMenu, subMenu, FormName
            """;

            var data = await _context.Database
                .SqlQueryRaw<RoleMenuDto>(
                    sql,
                    new SqlParameter("@roleId", request.RoleId)
                )
                .ToListAsync(cancellationToken);

            return new ApiResponseDto<List<RoleMenuDto>>
            {
                Success = true,
                Data = data
            };
        }
    }
}
