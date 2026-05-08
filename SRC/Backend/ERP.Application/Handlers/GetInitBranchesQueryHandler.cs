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
    public class GetInitBranchesQueryHandler : IRequestHandler<GetInitBranchesQuery, List<BranchesDto>>
    {
        private readonly ERPContext _dbContext;

        public GetInitBranchesQueryHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<BranchesDto>> Handle(GetInitBranchesQuery request, CancellationToken cancellationToken)
        {
            string strQuery;
            var parameters = new List<SqlParameter>();

            string selectColumns = @"
            B.Branch_Code AS BranchCode, 
            B.Branch_Code+' - '+B.Branch_Name AS BranchDisplay";

            // --- ADMIN USER QUERY ---
            if (request.UserType == "A")
            {
                strQuery = @$"
                SELECT DISTINCT {selectColumns}
                FROM Branch_Master B
                WHERE 
                    B.IsActive='Y' 
                    AND B.Branch_Code <> @CurrentBranchCode
                ORDER BY Branch_Code";
            }
            // --- NON-ADMIN USER QUERY ---
            else
            {
                strQuery = @$"
                SELECT DISTINCT {selectColumns}
                FROM Branch_Master B
                JOIN EmployeeMaster E ON E.UserCode=@UserCode AND E.IsActive='Y'
                JOIN EMP_LOGIN_ACCESS L ON E.UserCode=L.EMP_CODE AND L.ACCESS IN('Enable', 'Y')
                WHERE 
                    B.IsActive='Y' 
                    AND (CASE WHEN L.Branch_Code='ALL' THEN B.BRANCH_CODE ELSE L.BRANCH_CODE END) = B.BRANCH_CODE
                    AND B.Branch_Code <> @CurrentBranchCode
                ORDER BY Branch_Code";

                parameters.Add(new SqlParameter("@UserCode", request.UserCode));
            }

            parameters.Add(new SqlParameter("@CurrentBranchCode", request.CurrentBranchCode));

            // Execute the query securely
            var branches = await _dbContext.Database
                .SqlQueryRaw<BranchesDto>(strQuery, parameters.ToArray())
                .ToListAsync(cancellationToken);
            return branches;
        }
    }
}
