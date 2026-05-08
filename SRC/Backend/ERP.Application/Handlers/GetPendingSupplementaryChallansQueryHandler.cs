using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetPendingSupplementaryChallansQueryHandler
        : IRequestHandler<GetPendingSupplementaryChallansQuery, List<PendingSupplementaryChallanDto>>
    {
        private readonly ERPContext _context;

        public GetPendingSupplementaryChallansQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<PendingSupplementaryChallanDto>> Handle(
            GetPendingSupplementaryChallansQuery request,
            CancellationToken cancellationToken)
        {
            string sqlQuery = $@"
                SELECT
                CAST(Dwbno AS VARCHAR(50)) AS Docket,
                CAST(MNFNO AS VARCHAR(50)) AS PreviousChallanNo,
                MNFFromBranch AS FromBranch,
                MNFToBrn AS ToBranch,
                CAST(shortPcs AS VARCHAR(50)) AS Pcs
                FROM partChallanReceive
                WHERE MNFFromBranch = '{request.BranchCode}'";

            var result = await _context.Database
                .SqlQueryRaw<PendingSupplementaryChallanDto>(sqlQuery)
                .ToListAsync(cancellationToken);

            return result;
        }
    }
}
