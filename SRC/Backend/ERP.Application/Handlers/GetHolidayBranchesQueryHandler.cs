using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace ERP.Application.Handlers
{
    public class GetHolidayBranchesQuery : IRequest<List<HolidayBranchDto>>
    {
        public int DivCode { get; set; }
    }

    public class GetHolidayBranchesQueryHandler : IRequestHandler<GetHolidayBranchesQuery, List<HolidayBranchDto>>
    {
        private readonly OracleDbContext _context;

        public GetHolidayBranchesQueryHandler(OracleDbContext context)
        {
            _context = context;
        }

        public async Task<List<HolidayBranchDto>> Handle(GetHolidayBranchesQuery request, CancellationToken cancellationToken)
        {
            // Note: Schema might vary. In this project, CM_BRANCH is often used directly.
            string sql = @"SELECT DISTINCT 
                            BRANCH_CODE AS BranchCode, 
                            BRANCH_NAME AS BranchName,
                            (BRANCH_CODE || '-' || BRANCH_NAME) AS FullName
                           FROM CM_BRANCH 
                           WHERE DIV_CODE = {0} AND BRANCH_CODE = ACTR_CODE";

            var branches = await _context.Database.SqlQueryRaw<HolidayBranchDto>(sql, request.DivCode)
                .ToListAsync(cancellationToken);

            return branches;
        }
    }
}
