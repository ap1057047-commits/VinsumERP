using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetDocketReissueBranchesQueryHandler
    : IRequestHandler<GetDocketReissueBranchesQuery, IReadOnlyList<DocketReissueBranchDto>>
{
    private readonly ERPContext _context;

    public GetDocketReissueBranchesQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<DocketReissueBranchDto>> Handle(
        GetDocketReissueBranchesQuery request,
        CancellationToken cancellationToken)
    {
        var branches = await _context.BranchMasters
            .AsNoTracking()
            .Where(b => b.IsActive == "Y")
            .OrderBy(b => b.BranchName)
            .Select(b => new DocketReissueBranchDto
            {
                BranchCode = b.BranchCode.Trim(),
                BranchName = b.BranchName.Trim()
            })
            .ToListAsync(cancellationToken);

        return branches;
    }
}




