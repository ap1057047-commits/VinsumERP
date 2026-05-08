using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetBranchRequirementsHandler : IRequestHandler<GetBranchRequirementQuery, List<BranchRequirement>>
    {
        private readonly ERPContext _context;

        public GetBranchRequirementsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<BranchRequirement>> Handle(GetBranchRequirementQuery request, CancellationToken cancellationToken)
        {
            return await _context.Database
            .SqlQueryRaw<BranchRequirement>(
                @"EXEC uspAdminModuleGetData @ACTION = 'getRequirementMasterData'"
            )
            .ToListAsync(cancellationToken);
        }
    }
}
