using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetCustomerLocationQueryHandler : IRequestHandler<GetCustomerLocationQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _context;

        public GetCustomerLocationQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<DropdownItemDto>> Handle(GetCustomerLocationQuery request, CancellationToken cancellationToken)
        {
            if (!request.IsOtherParty)
            {
                return new List<DropdownItemDto>();
            }

            string sqlQuery = $@"
            SELECT 
                BRANCH_CODE AS Value, 
                BRANCH_CODE + '--' + BRANCH_NAME AS Text 
            FROM BRANCH_MASTER 
            WHERE ISACTIVE='Y' 
            ORDER BY BRANCH_CODE";

            var branches = await _context.Database
                .SqlQueryRaw<DropdownItemDto>(sqlQuery)
                .ToListAsync(cancellationToken);

            return branches;
        }
    }
}
