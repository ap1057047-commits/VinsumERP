using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetDocketMaterialsQueryHandler : IRequestHandler<GetDocketMaterialsQuery, IReadOnlyList<DocketMaterialDto>>
{
    private readonly ERPContext _context;

    private const string Sql = @"
SELECT DISTINCT
    Code = ISNULL(NULLIF(LTRIM(RTRIM(Material)), ''), 'UNKNOWN'),
    Description = ISNULL(NULLIF(LTRIM(RTRIM(Material)), ''), 'UNKNOWN')
FROM DWB_DATA WITH (NOLOCK)
WHERE Material IS NOT NULL";

    public GetDocketMaterialsQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<DocketMaterialDto>> Handle(GetDocketMaterialsQuery request, CancellationToken cancellationToken)
    {
        var materials = await _context.Database
            .SqlQueryRaw<DocketMaterialDto>(Sql)
            .ToListAsync(cancellationToken);

        return materials;
    }
}










