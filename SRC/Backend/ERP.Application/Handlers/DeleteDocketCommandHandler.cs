using System;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class DeleteDocketCommandHandler : IRequestHandler<DeleteDocketCommand, DocketDeleteCommandResult>
{
    private readonly ERPContext _context;

    public DeleteDocketCommandHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<DocketDeleteCommandResult> Handle(DeleteDocketCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.DocketNo))
        {
            return DocketDeleteCommandResult.Fail("Docket number is required.");
        }

        var docketNo = request.DocketNo.Trim();
        var deletedBy = string.IsNullOrWhiteSpace(request.DeletedBy) ? "SYSTEM" : request.DeletedBy.Trim();
        var reason = string.IsNullOrWhiteSpace(request.Reason) ? "Deleted via ERP portal" : request.Reason.Trim();
        if (reason.Length > 500)
        {
            reason = reason[..500];
        }

        var docketParam = new SqlParameter("@DocketNo", docketNo);
        var deletedByParam = new SqlParameter("@DeletedBy", deletedBy);
        var remarksParam = new SqlParameter("@Remarks", reason);

        const string fetchStatusSql = @"SELECT TOP 1 ISNULL(DELETED,'N') AS DeletedFlag FROM DWB_DATA WHERE DWBNO=@DocketNo";

        var deleteStatus = await _context.Database
            .SqlQueryRaw<string?>(fetchStatusSql, docketParam)
            .FirstOrDefaultAsync(cancellationToken);

        if (deleteStatus is null)
        {
            return DocketDeleteCommandResult.Fail($"Docket {docketNo} not found.");
        }

        if (string.Equals(deleteStatus, "Y", StringComparison.OrdinalIgnoreCase))
        {
            return DocketDeleteCommandResult.Fail($"Docket {docketNo} is already marked as deleted.");
        }

        const string billingCheckSql = @"SELECT TOP 1 1 FROM BillDetail WHERE DWBNO=@DocketNo";

        var isBilled = await _context.Database
            .SqlQueryRaw<int?>(billingCheckSql, docketParam)
            .AnyAsync(cancellationToken);

        if (isBilled)
        {
            return DocketDeleteCommandResult.Fail("Docket is billed and cannot be deleted.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            const string markDeletedSql = @"
UPDATE DWB_DATA
SET DELETED='Y',
    MODIFIED_BY=@DeletedBy,
    MODIFIED_DATE=GETDATE()
WHERE DWBNO=@DocketNo";

            var affectedRows = await _context.Database
                .ExecuteSqlRawAsync(markDeletedSql, cancellationToken, docketParam, deletedByParam);

            if (affectedRows == 0)
            {
                await transaction.RollbackAsync(cancellationToken);
                return DocketDeleteCommandResult.Fail("Failed to update docket status.");
            }

            const string logSql = @"
IF EXISTS (SELECT 1 FROM DWB_DEPS_REMOVE WHERE DWBNO=@DocketNo)
BEGIN
    UPDATE DWB_DEPS_REMOVE
    SET REMARKS = @Remarks,
        CREATED_BY = @DeletedBy,
        CREATED_ON = GETDATE()
    WHERE DWBNO=@DocketNo;
END
ELSE
BEGIN
    INSERT INTO DWB_DEPS_REMOVE (DWBNO, REMARKS, CREATED_BY, CREATED_ON)
    VALUES (@DocketNo, @Remarks, @DeletedBy, GETDATE());
END";

            await _context.Database.ExecuteSqlRawAsync(logSql, cancellationToken, docketParam, remarksParam, deletedByParam);

            await transaction.CommitAsync(cancellationToken);

            return DocketDeleteCommandResult.Ok($"Docket {docketNo} deleted successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return DocketDeleteCommandResult.Fail($"Failed to delete docket: {ex.Message}");
        }
    }
}

