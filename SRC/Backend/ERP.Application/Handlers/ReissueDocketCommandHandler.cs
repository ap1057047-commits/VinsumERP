using System;
using System.Data;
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

public class ReissueDocketCommandHandler : IRequestHandler<ReissueDocketCommand, DocketReissueResultDto>
{
    private readonly ERPContext _context;

    private const string UpdateSql = @"
UPDATE DWB_DATA
SET DELIVERY_BRN = @BranchCode,
    DeliveryBrnID = @BranchId,
    Modified_By = @UpdatedBy,
    Modified_Date = GETDATE()
WHERE CAST(DWBNO AS VARCHAR(30)) = @DocketNo";

    public ReissueDocketCommandHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<DocketReissueResultDto> Handle(ReissueDocketCommand request, CancellationToken cancellationToken)
    {
        var docketNo = request.DocketNo?.Trim();
        var branchCode = request.IssueToBranch?.Trim();
        var updatedBy = string.IsNullOrWhiteSpace(request.UpdatedBy)
            ? "SYSTEM"
            : request.UpdatedBy!.Trim();

        if (string.IsNullOrWhiteSpace(docketNo))
        {
            return new DocketReissueResultDto
            {
                Success = false,
                Message = "Docket number is required."
            };
        }

        if (string.IsNullOrWhiteSpace(branchCode))
        {
            return new DocketReissueResultDto
            {
                Success = false,
                Message = "Target branch is required."
            };
        }

        var branch = await _context.BranchMasters
            .AsNoTracking()
            .Where(b => b.IsActive == "Y" && b.BranchCode.Trim() == branchCode)
            .Select(b => new BranchLookupRow
            {
                Id = b.Id,
                BranchCode = b.BranchCode.Trim(),
                BranchName = b.BranchName.Trim()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (branch is null)
        {
            return new DocketReissueResultDto
            {
                Success = false,
                Message = $"Branch '{branchCode}' not found or inactive."
            };
        }

        var parameters = new[]
        {
            new SqlParameter("@BranchCode", SqlDbType.VarChar, 50) { Value = branch.BranchCode },
            new SqlParameter("@BranchId", SqlDbType.Int) { Value = branch.Id },
            new SqlParameter("@UpdatedBy", SqlDbType.VarChar, 100) { Value = updatedBy },
            new SqlParameter("@DocketNo", SqlDbType.VarChar, 30) { Value = docketNo }
        };

        try
        {
            var rows = await _context.Database.ExecuteSqlRawAsync(UpdateSql, parameters, cancellationToken);

            if (rows == 0)
            {
                return new DocketReissueResultDto
                {
                    Success = false,
                    Message = $"Docket '{docketNo}' not found."
                };
            }

            return new DocketReissueResultDto
            {
                Success = true,
                Message = $"Docket {docketNo} re-issued to branch {branch.BranchCode}.",
                UpdatedOn = DateTime.UtcNow
            };
        }
        catch (SqlException ex)
        {
            return new DocketReissueResultDto
            {
                Success = false,
                Message = $"Failed to re-issue docket: {ex.Message}"
            };
        }
    }

    private sealed class BranchLookupRow
    {
        public int Id { get; set; }

        public string BranchCode { get; set; } = string.Empty;

        public string BranchName { get; set; } = string.Empty;
    }
}


