using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetBillDispatchBranchesQueryHandler : IRequestHandler<GetBillDispatchBranchesQuery, IReadOnlyList<BillDispatchBranchDto>>
{
    private readonly ERPContext _context;

    public GetBillDispatchBranchesQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<BillDispatchBranchDto>> Handle(GetBillDispatchBranchesQuery request, CancellationToken cancellationToken)
    {
        const string sql = @"
SELECT 
    BranchCode = Branch_Code,
    BranchName = Branch_Name
FROM branch_master
WHERE IsActive = 'Y'
ORDER BY Branch_Name";

        return await _context.Database
            .SqlQueryRaw<BillDispatchBranchDto>(sql)
            .ToListAsync(cancellationToken);
    }
}

