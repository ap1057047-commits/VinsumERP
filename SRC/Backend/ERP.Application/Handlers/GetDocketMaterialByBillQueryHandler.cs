using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetDocketMaterialByBillQueryHandler : IRequestHandler<GetDocketMaterialByBillQuery, DocketMaterialDetailsDto?>
{
    private readonly ERPContext _context;

    private const string Sql = @"
SELECT TOP (1)
    BillNo = CAST(D.DWBNO AS VARCHAR(30)),
    DocketNo = CAST(D.DWBNO AS VARCHAR(30)),
    CurrentMaterial = ISNULL(LTRIM(RTRIM(D.Material)), ''),
    ProductCode = ISNULL(LTRIM(RTRIM(D.Product_Code)), '')
FROM DWB_DATA D WITH (NOLOCK)
WHERE CAST(D.DWBNO AS VARCHAR(30)) = @BillNo";

    public GetDocketMaterialByBillQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<DocketMaterialDetailsDto?> Handle(GetDocketMaterialByBillQuery request, CancellationToken cancellationToken)
    {
        var billParam = new SqlParameter("@BillNo", request.BillNo.Trim());

        var results = await _context.Database
            .SqlQueryRaw<DocketMaterialDetailsDto>(Sql, billParam)
            .ToListAsync(cancellationToken);

        return results.FirstOrDefault();
    }
}










