using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetMenuSearchHandler : IRequestHandler<GetMenuSearchQuery, List<MenuSearchDto>>
    {
        private readonly ERPContext _dbContext;

        public GetMenuSearchHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<MenuSearchDto>> Handle(GetMenuSearchQuery request, CancellationToken cancellationToken)
        {
            // 1. Sanitize input for SQL LIKE operator
            string searchPattern = $"%{request.PrefixText.Replace(" ", "%")}%";

            string strQuery;
            var parameters = new List<SqlParameter>();

            // 2. Build Query based on UserType ("A" or Others)
            if (request.UserType == "A")
            {
                // Admin/Super User Query
                strQuery = @"
                ;WITH CTE AS (
                SELECT DISTINCT 
                    CONCAT(
                        (SELECT TOP 1 B.MENU_DISPLAY_NAME FROM MENU_MAST B WHERE A.main_menu=B.main_menu AND B.sub_menu=0 AND B.sub_menu_child=0), 
                        ' | ',
                        A.[Menu_Display_Name]
                    ) AS Text,
                    A.[form_url] AS FormUrl,
                    A.[react_url] AS ReactUrl
                FROM dbo.[menu_mast] a 
                WHERE 
                    a.Menu_Display_Name LIKE @SearchPattern 
                    AND a.menu_status = 'ENABLE' 
                    AND A.sub_menu > 0 
                    AND A.sub_menu_child > 0
                    -- ERP Type Check
                    AND 1 = CASE WHEN @ErpType=0 THEN 1 WHEN A.ERP IN (@ErpType, 0) THEN 1 ELSE 0 END
                ) 
                SELECT TOP 20 * FROM CTE ORDER BY Text";

                parameters.Add(new SqlParameter("@ErpType", request.ErpType));
            }
            else
            {
                // Non-Admin User Query (UNION of role-based access and direct access)
                strQuery = @"
                SELECT TOP 20 * FROM (
                -- 1. Role-Based Access
                SELECT DISTINCT 
                    CONCAT(
                        (SELECT TOP 1 B.MENU_DISPLAY_NAME FROM MENU_MAST B WHERE A.main_menu=B.main_menu AND B.sub_menu=0 AND B.sub_menu_child=0), 
                        ' | ',
                        A.[Menu_Display_Name]
                    ) AS Text,
                    A.[form_url] AS FormUrl,
                    A.[react_url] AS ReactUrl
                FROM dbo.[menu_mast] a
                JOIN role_detail d ON a.menu_no=d.menu_id AND d.access_status = 'Enable'
                JOIN menu_role e ON d.role_id=e.role_id
                JOIN emp_login_access f ON e.role_id=f.role_id AND f.emp_code=@UserCode
                JOIN Branch_Master bm ON a.BRANCH_TYPE LIKE '%'+ bm.BRANCH_TYPE +'%' AND @BranchCode=bm.Branch_Code
                WHERE 
                    a.menu_status = 'ENABLE'
                    AND F.BRANCH_CODE = (CASE WHEN F.Branch_Code='ALL' THEN F.BRANCH_CODE ELSE @BranchCode END)
                    -- ERP Type Check
                    AND 1 = CASE WHEN @ErpType=0 THEN 1 WHEN A.ERP IN (@ErpType,0) THEN 1 ELSE 0 END 
                    AND A.Menu_Display_Name LIKE @SearchPattern 
                    AND A.sub_menu > 0 
                    AND A.sub_menu_child > 0
                
                UNION ALL
                
                -- 2. Direct Access (Role ID 9999)
                SELECT DISTINCT 
                    CONCAT(
                        (SELECT TOP 1 B.MENU_DISPLAY_NAME FROM MENU_MAST B WHERE A.main_menu=B.main_menu AND B.sub_menu=0 AND B.sub_menu_child=0), 
                        ' | ',
                        A.[Menu_Display_Name]
                    ) AS Text,
                    A.[form_url] AS FormUrl,
                    A.[react_url] AS ReactUrl
                FROM dbo.[menu_mast] a 
                JOIN EMP_Login_Access E ON(A.main_menu=E.main_menu AND A.sub_menu=E.sub_menu AND A.sub_menu_child=E.sub_menu_child) 
                WHERE 
                    a.sub_menu > 0 
                    AND a.sub_menu_child > 0 
                    AND a.menu_status = 'ENABLE' 
                    AND role_id=9999 
                    AND A.Menu_Display_Name LIKE @SearchPattern 
                    AND emp_code=@UserCode 
                    AND E.branch_code=(CASE WHEN E.Branch_Code='ALL' THEN E.BRANCH_CODE ELSE @BranchCode END)
                    -- ERP Type Check
                    AND 1 = CASE WHEN @ErpType=0 THEN 1 WHEN A.ERP IN (@ErpType,0) THEN 1 ELSE 0 END
                ) AS FF ORDER BY Text";

                parameters.Add(new SqlParameter("@UserCode", request.UserCode));
                parameters.Add(new SqlParameter("@BranchCode", request.BranchCode));
                parameters.Add(new SqlParameter("@ErpType", request.ErpType));
            }

            // Add the mandatory search pattern parameter
            parameters.Add(new SqlParameter("@SearchPattern", searchPattern));

            // 3. Execute Query and return DTO list
            return await _dbContext.Database
                .SqlQueryRaw<MenuSearchDto>(strQuery, parameters.ToArray())
                .ToListAsync(cancellationToken);
        }
    }
}
