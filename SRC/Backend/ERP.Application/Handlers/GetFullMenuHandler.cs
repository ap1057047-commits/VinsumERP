using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetFullMenuHandler : IRequestHandler<GetFullMenuQuery, List<MenuItemDto>>
    {
        private readonly ERPContext _dbContext;

        public GetFullMenuHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<MenuItemDto>> Handle(GetFullMenuQuery request, CancellationToken cancellationToken)
        {
            string strQuery;
            var parameters = new List<SqlParameter>();

            string selectMenuColumns = @"
            A.[menu_no] AS MenuNo, 
            A.[main_menu] AS MainMenu,
            A.[sub_menu] AS SubMenu,
            A.[sub_menu_child] AS SubMenuChild,
            A.[Menu_Display_Name] AS MenuDisplayName,
            A.[form_url] AS FormUrl,
            A.[react_url] AS ReactUrl,
            CONVERT(INT,ISNULL(A.[display_sr_no],99)) AS DisplaySrNo,
            A.[form_version] AS FormVersion,
            A.[entry_date] AS EntryDate";

            if (request.UserType == "A")
            {
                strQuery = @$"DECLARE @E INT = @ErpType;
                WITH CTE AS (
                SELECT DISTINCT {selectMenuColumns}
                FROM dbo.[menu_mast] a 
                WHERE a.sub_menu=0 and a.sub_menu_child=0 and a.menu_status = 'ENABLE' 
                
                UNION
                
                SELECT DISTINCT {selectMenuColumns}
                FROM dbo.[menu_mast] a 
                WHERE a.menu_status = 'ENABLE' 
                AND 1 = CASE WHEN @E=0 THEN 1 WHEN A.ERP IN (@E,0) THEN 1 ELSE 0 END
                ) 
                SELECT * FROM CTE A 
                WHERE A.MainMenu IN (SELECT DISTINCT B.MainMenu FROM CTE B WHERE B.SubMenuChild<>0)
                AND 1=CASE 
                    WHEN A.SubMenu=0 THEN 1 
                    WHEN A.SubMenu IN (SELECT DISTINCT B.SubMenu FROM CTE B WHERE A.MainMenu=B.MainMenu AND B.SubMenuChild<>0) THEN 1 
                    ELSE 2 
                END
                ORDER BY 2, 3, 7";

                parameters.Add(new SqlParameter("@ErpType", request.ErpType));
            }
            else
            {
                strQuery = @$"
                ;WITH CTE AS (
                -- 1. Main Menu (sub=0, child=0)
                SELECT DISTINCT {selectMenuColumns}
                FROM dbo.[menu_mast] a WHERE a.sub_menu=0 and a.sub_menu_child=0 and a.menu_status = 'ENABLE'
                
                UNION
                
                -- 2. Sub Menu (sub>0, child=0)
                SELECT DISTINCT {selectMenuColumns}
                FROM dbo.[menu_mast] a WHERE a.sub_menu>0 and a.sub_menu_child=0 and a.menu_status = 'ENABLE'
                
                UNION
                
                -- 3. Role-Based Child Menus (sub>0, child>0)
                SELECT DISTINCT {selectMenuColumns}
                FROM dbo.[menu_mast] a
                JOIN role_detail d ON a.menu_no=d.menu_id and d.access_status = 'Enable'
                JOIN menu_role e ON d.role_id=e.role_id
                JOIN emp_login_access f ON e.role_id=f.role_id and f.emp_code=@UserCode
                JOIN Branch_Master bm ON a.BRANCH_TYPE like '%'+ bm.BRANCH_TYPE +'%' AND @BranchCode=bm.Branch_Code 
                WHERE a.menu_status = 'ENABLE'
                AND F.BRANCH_CODE = (CASE WHEN F.Branch_Code='ALL' THEN F.BRANCH_CODE ELSE @BranchCode END)
                AND 1=CASE WHEN @ErpType=0 THEN 1 WHEN A.ERP IN (@ErpType,0) THEN 1 ELSE 0 END 
                
                UNION ALL
                
                -- 4. Direct Access Child Menus (Role ID 9999)
                SELECT DISTINCT {selectMenuColumns}
                FROM dbo.[menu_mast] a 
                JOIN EMP_Login_Access E ON(A.main_menu=E.main_menu AND A.sub_menu=E.sub_menu AND A.sub_menu_child=E.sub_menu_child) 
                WHERE a.sub_menu>0 and a.sub_menu_child>0 and a.menu_status = 'ENABLE' 
                AND role_id=9999 
                AND emp_code=@UserCode 
                AND E.branch_code=(CASE WHEN E.Branch_Code='ALL' THEN E.BRANCH_CODE ELSE @BranchCode END)
                AND 1=CASE WHEN @ErpType=0 THEN 1 WHEN A.ERP IN (@ErpType,0) THEN 1 ELSE 0 END 
                ) 
                SELECT * FROM CTE A 
                WHERE A.MainMenu IN (SELECT DISTINCT B.MainMenu FROM CTE B WHERE B.SubMenuChild<>0)
                AND 1=CASE 
                    WHEN A.SubMenu=0 THEN 1 
                    WHEN A.SubMenu IN (SELECT DISTINCT B.SubMenu FROM CTE B WHERE A.MainMenu=B.MainMenu AND B.SubMenuChild<>0) THEN 1 
                    ELSE 2 
                END
                ORDER BY 2, 3, 7";

                parameters.Add(new SqlParameter("@UserCode", request.UserCode));
                parameters.Add(new SqlParameter("@BranchCode", request.BranchCode));
                parameters.Add(new SqlParameter("@ErpType", request.ErpType));
            }

            // Execute the query securely
            return await _dbContext.Database
                .SqlQueryRaw<MenuItemDto>(strQuery, parameters.ToArray())
                .ToListAsync(cancellationToken);
        }
    }
}
