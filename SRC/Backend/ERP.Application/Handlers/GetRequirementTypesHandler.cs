using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetRequirementTypesHandler : IRequestHandler<GetRequirementTypesQuery, List<RequirementTypeDto>>
    {
        private readonly ERPContext _context;

        public GetRequirementTypesHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<RequirementTypeDto>> Handle(
            GetRequirementTypesQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.Database
                .SqlQueryRaw<RequirementTypeDto>(
                    @"EXEC uspAdminModuleGetData @ACTION = 'getRequirementTypeData'"
                )
                .ToListAsync(cancellationToken);
        }
    }
}
