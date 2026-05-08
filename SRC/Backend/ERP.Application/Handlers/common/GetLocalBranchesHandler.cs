using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs.Common;
using ERP.Application.Queries.Common;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers.Common
{
    public class GetLocalBranchesHandler
        : IRequestHandler<GetLocalBranchesQuery, List<BranchDto>>
    {
        private readonly ERPContext _context;

        public GetLocalBranchesHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<BranchDto>> Handle(
            GetLocalBranchesQuery request,
            CancellationToken cancellationToken)
        {
            var sql = @"SELECT BRANCH_CODE CODE, BRANCH_CODE +' > '+BRANCH_NAME NAME FROM BRANCH_MASTER WHERE ISACTIVE='Y' ORDER BY 1";

            return await _context.Database
                .SqlQueryRaw<BranchDto>(
                    sql)
                .ToListAsync(cancellationToken);
        }
    }
}
