using System;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class UpdateDocketMaterialCommandHandler : IRequestHandler<UpdateDocketMaterialCommand, UpdateDocketMaterialResultDto>
{
    private readonly ERPContext _context;

    private const string UpdateSql = @"
UPDATE DWB_DATA
SET Material = @MaterialCode,
    Modified_By = @UpdatedBy,
    Modified_Date = GETDATE()
WHERE CAST(DWBNO AS VARCHAR(30)) = @BillNo";

    public UpdateDocketMaterialCommandHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<UpdateDocketMaterialResultDto> Handle(UpdateDocketMaterialCommand request, CancellationToken cancellationToken)
    {
        var billNo = request.BillNo.Trim();
        var materialCode = request.MaterialCode.Trim();

        if (string.IsNullOrWhiteSpace(billNo) || string.IsNullOrWhiteSpace(materialCode))
        {
            return new UpdateDocketMaterialResultDto
            {
                Success = false,
                Message = "Bill number and material code are required."
            };
        }

        var parameters = new[]
        {
            new SqlParameter("@BillNo", billNo),
            new SqlParameter("@MaterialCode", materialCode),
            new SqlParameter("@UpdatedBy", request.UpdatedBy ?? "SYSTEM")
        };

        var rows = await _context.Database.ExecuteSqlRawAsync(UpdateSql, parameters, cancellationToken);

        if (rows == 0)
        {
            return new UpdateDocketMaterialResultDto
            {
                Success = false,
                Message = "Bill number not found."
            };
        }

        return new UpdateDocketMaterialResultDto
        {
            Success = true,
            Message = "Material updated successfully."
        };
    }
}










