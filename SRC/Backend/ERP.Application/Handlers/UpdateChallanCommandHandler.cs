using System;
using System.Data.Common;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class UpdateChallanCommandHandler : IRequestHandler<UpdateChallanCommand, UpdateChallanResultDto>
{
    private readonly ERPContext _context;

    public UpdateChallanCommandHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<UpdateChallanResultDto> Handle(UpdateChallanCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ChallanNo))
        {
            throw new ArgumentException("Challan number is required", nameof(request.ChallanNo));
        }

        if (string.IsNullOrWhiteSpace(request.ToBranch))
        {
            throw new ArgumentException("Destination branch is required", nameof(request.ToBranch));
        }

        if (string.IsNullOrWhiteSpace(request.Mode))
        {
            throw new ArgumentException("Mode is required", nameof(request.Mode));
        }

        if (string.IsNullOrWhiteSpace(request.VehicleNo))
        {
            throw new ArgumentException("Vehicle number is required", nameof(request.VehicleNo));
        }

        if (string.IsNullOrWhiteSpace(request.Status))
        {
            throw new ArgumentException("Status is required", nameof(request.Status));
        }

        var ackInd = string.Equals(request.Status, "Delivered", StringComparison.OrdinalIgnoreCase) ? "Y" : "N";
        var modifiedBy = string.IsNullOrWhiteSpace(request.ModifiedBy) ? "ERPAPI" : request.ModifiedBy.Trim();

        const string updateHeaderSql = @"
            UPDATE MnfHeader
            SET ToBrn = @ToBranch,
                Mode = @Mode,
                LorryId = @VehicleNo,
                ManifestPcs = CASE WHEN @Packages IS NULL THEN ManifestPcs ELSE @Packages END,
                ManifestWeight = CASE WHEN @Weight IS NULL THEN ManifestWeight ELSE @Weight END,
                Ack_Ind = @AckInd,
                Ack_Date = CASE WHEN @AckInd = 'Y' THEN ISNULL(Ack_Date, GETDATE()) ELSE NULL END,
                Ack_EntryDate = CASE WHEN @AckInd = 'Y' THEN ISNULL(Ack_EntryDate, GETDATE()) ELSE NULL END,
                Ack_By = CASE WHEN @AckInd = 'Y' THEN @ModifiedBy ELSE NULL END,
                Modified_By = @ModifiedBy,
                Modified_On = GETDATE()
            WHERE CAST(RefNo AS VARCHAR(20)) = @ChallanNo
               OR (MnfNo IS NOT NULL AND CAST(MnfNo AS VARCHAR(20)) = @ChallanNo);
        ";

        const string updateDetailSql = @"
            UPDATE TCS_CHALLAN_DETAIL
            SET TOBRN = @ToBranch,
                MODE = @Mode,
                LORRYID = @VehicleNo,
                MANIFESTPCS = CASE WHEN @Packages IS NULL THEN MANIFESTPCS ELSE @Packages END,
                MANIFESTWEIGHT = CASE WHEN @Weight IS NULL THEN MANIFESTWEIGHT ELSE @Weight END
            WHERE CAST(REFNO AS VARCHAR(20)) = @ChallanNo;
        ";

        var connection = _context.Database.GetDbConnection();
        var wasClosed = connection.State == System.Data.ConnectionState.Closed;

        if (wasClosed)
        {
            await connection.OpenAsync(cancellationToken);
        }

        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            var headerUpdated = await ExecuteNonQueryAsync(connection, transaction, updateHeaderSql, request, ackInd, modifiedBy, cancellationToken);

            if (headerUpdated == 0)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new UpdateChallanResultDto
                {
                    Success = false,
                    Message = $"Challan {request.ChallanNo} was not found."
                };
            }

            await ExecuteNonQueryAsync(connection, transaction, updateDetailSql, request, ackInd, modifiedBy, cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return new UpdateChallanResultDto
            {
                Success = true,
                Message = "Challan updated successfully."
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new Exception($"Unable to update challan {request.ChallanNo}: {ex.Message}", ex);
        }
        finally
        {
            if (wasClosed && connection.State == System.Data.ConnectionState.Open)
            {
                await connection.CloseAsync();
            }
        }
    }

    private static async Task<int> ExecuteNonQueryAsync(
        DbConnection connection,
        DbTransaction transaction,
        string sql,
        UpdateChallanCommand request,
        string ackInd,
        string modifiedBy,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Transaction = transaction;

        var challanParam = command.CreateParameter();
        challanParam.ParameterName = "@ChallanNo";
        challanParam.Value = request.ChallanNo.Trim();
        command.Parameters.Add(challanParam);

        var toBranchParam = command.CreateParameter();
        toBranchParam.ParameterName = "@ToBranch";
        toBranchParam.Value = request.ToBranch.Trim().ToUpperInvariant();
        command.Parameters.Add(toBranchParam);

        var modeParam = command.CreateParameter();
        modeParam.ParameterName = "@Mode";
        modeParam.Value = request.Mode.Trim().ToUpperInvariant();
        command.Parameters.Add(modeParam);

        var vehicleParam = command.CreateParameter();
        vehicleParam.ParameterName = "@VehicleNo";
        vehicleParam.Value = request.VehicleNo.Trim().ToUpperInvariant();
        command.Parameters.Add(vehicleParam);

        var packagesParam = command.CreateParameter();
        packagesParam.ParameterName = "@Packages";
        packagesParam.Value = request.Packages.HasValue ? request.Packages.Value : DBNull.Value;
        command.Parameters.Add(packagesParam);

        var weightParam = command.CreateParameter();
        weightParam.ParameterName = "@Weight";
        weightParam.Value = request.Weight.HasValue ? request.Weight.Value : DBNull.Value;
        command.Parameters.Add(weightParam);

        var ackParam = command.CreateParameter();
        ackParam.ParameterName = "@AckInd";
        ackParam.Value = ackInd;
        command.Parameters.Add(ackParam);

        var modifiedParam = command.CreateParameter();
        modifiedParam.ParameterName = "@ModifiedBy";
        modifiedParam.Value = modifiedBy;
        command.Parameters.Add(modifiedParam);

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }
}

