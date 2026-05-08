using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    internal class GetIndentNoQueryHandler : IRequestHandler<GetIndentNoQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _context;

        public GetIndentNoQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<DropdownItemDto>> Handle(GetIndentNoQuery request, CancellationToken cancellationToken)
        {
            string sqlQuery = $@"
                SELECT 
                    CAST(IndentNumber AS VARCHAR) AS Value, 
                    CAST(IndentNumber AS VARCHAR) AS Text 
                FROM IndentRequest 
                WHERE 
                    DKT_NO IS NULL 
                    AND PickupBranch='{request.PickupBranchCode}' 
                    AND Destination='{request.DestinationBranchCode}'";

            var indentNumbers = await _context.Database
                .SqlQueryRaw<DropdownItemDto>(sqlQuery)
                .ToListAsync(cancellationToken);

            return indentNumbers;
        }
    }
}
