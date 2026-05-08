using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetControllingBranchOptionsQueryHandler
    : IRequestHandler<GetControllingBranchOptionsQuery, List<ControllingBranchOptionDto>>
    {
        private readonly ERPContext _context;

        public GetControllingBranchOptionsQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<ControllingBranchOptionDto>> Handle(
            GetControllingBranchOptionsQuery request,
            CancellationToken cancellationToken)
        {
            var fromBranches =
                _context.BranchMasters
                    .Where(b => b.IsActive == "Y")
                    .Select(b => b.BranchCode);

            var fromCustomers =
                _context.Customers
                    .Where(c => c.ControllingBranch != null)
                    .Select(c => c.ControllingBranch);

            var union =
                fromBranches
                    .Union(fromCustomers)
                    .Distinct()
                    .OrderBy(x => x)
                    .Select(x => new ControllingBranchOptionDto(x));

            return await union.ToListAsync(cancellationToken);
        }
    }
}
