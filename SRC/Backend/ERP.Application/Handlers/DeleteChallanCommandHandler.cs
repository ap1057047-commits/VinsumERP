using System.Data.Common;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class DeleteChallanCommandHandler : IRequestHandler<DeleteChallanCommand, DeleteChallanResultDto>
{
    private readonly ERPContext _context;

    public DeleteChallanCommandHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<DeleteChallanResultDto> Handle(DeleteChallanCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ChallanNo))
        {
            throw new ArgumentException("Challan number is required", nameof(request.ChallanNo));
        }

        var connection = _context.Database.GetDbConnection();
        var wasClosed = connection.State == System.Data.ConnectionState.Closed;

        if (wasClosed)
        {
            await connection.OpenAsync(cancellationToken);
        }

        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            var challanIdentifier = request.ChallanNo.Trim();
            var headerId = await GetMnfHdrIdAsync(connection, transaction, challanIdentifier, cancellationToken);
            if (headerId == null)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new DeleteChallanResultDto
                {
                    Success = false,
                    Message = $"Challan {request.ChallanNo} not found."
                };
            }

            await DeleteDetailsAsync(connection, transaction, headerId.Value, cancellationToken);
            await DeleteHeaderAsync(connection, transaction, headerId.Value, cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return new DeleteChallanResultDto
            {
                Success = true,
                Message = "Challan deleted successfully."
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new Exception($"Unable to delete challan {request.ChallanNo}: {ex.Message}", ex);
        }
        finally
        {
            if (wasClosed && connection.State == System.Data.ConnectionState.Open)
            {
                await connection.CloseAsync();
            }
        }
    }

    private static async Task<int?> GetMnfHdrIdAsync(DbConnection connection, DbTransaction transaction, string challanNo, CancellationToken cancellationToken)
    {
        const string sql = @"
            SELECT TOP (1) M.MnfHdrId
            FROM MnfHeader M WITH (NOLOCK)
            WHERE CAST(M.RefNo AS VARCHAR(20)) = @ChallanNo
               OR (M.MnfNo IS NOT NULL AND CAST(M.MnfNo AS VARCHAR(20)) = @ChallanNo)
               OR CAST(M.MnfHdrId AS VARCHAR(20)) = @ChallanNo;";

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Transaction = transaction;

        var challanParam = command.CreateParameter();
        challanParam.ParameterName = "@ChallanNo";
        challanParam.Value = challanNo;
        command.Parameters.Add(challanParam);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is DBNull or null ? null : Convert.ToInt32(result);
    }

    private static async Task DeleteDetailsAsync(DbConnection connection, DbTransaction transaction, int mnfHdrId, CancellationToken cancellationToken)
    {
        const string deleteDetailsSql = @"DELETE FROM Tblmnfdetail WHERE MnfHdrId = @MnfHdrId;";

        await using var command = connection.CreateCommand();
        command.CommandText = deleteDetailsSql;
        command.Transaction = transaction;

        var idParam = command.CreateParameter();
        idParam.ParameterName = "@MnfHdrId";
        idParam.Value = mnfHdrId;
        command.Parameters.Add(idParam);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task DeleteHeaderAsync(DbConnection connection, DbTransaction transaction, int mnfHdrId, CancellationToken cancellationToken)
    {
        const string deleteHeaderSql = @"DELETE FROM MnfHeader WHERE MnfHdrId = @MnfHdrId;";

        await using var command = connection.CreateCommand();
        command.CommandText = deleteHeaderSql;
        command.Transaction = transaction;

        var idParam = command.CreateParameter();
        idParam.ParameterName = "@MnfHdrId";
        idParam.Value = mnfHdrId;
        command.Parameters.Add(idParam);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}









