using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers;

public class GetCcpShipmentPendingHandler : IRequestHandler<GetCcpShipmentPendingQuery, List<object>>
{
    private readonly ERPContext _context;

    public GetCcpShipmentPendingHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<object>> Handle(GetCcpShipmentPendingQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var list = new List<object>();
            var query = "SELECT DWBNO, REQUEST_DATE, SHIPMENT_ID FROM CCP_SHIPMENT_UPLOAD";

            using var command = connection.CreateCommand();
            command.CommandText = query;

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var obj = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    obj[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }
                list.Add(obj);
            }

            return list;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class SubmitCcpShipmentHandler : IRequestHandler<SubmitCcpShipmentCommand, object>
{
    private readonly ERPContext _context;

    public SubmitCcpShipmentHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<object> Handle(SubmitCcpShipmentCommand request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            var req = request.Request;
            var arr = req.DwbNumbers?.Split(',') ?? Array.Empty<string>();
            int inserted = 0;
            int updated = 0;

            foreach (var raw in arr)
            {
                var item = raw.Replace("\n", "").Replace("\r", "").Trim();
                if (string.IsNullOrEmpty(item)) continue;

                // Check if DWB exists and origin is CCP
                var checkQuery = "SELECT COUNT(1) FROM DWB_DATA WHERE DWBNO = @dwb AND ORIGIN = 'CCP'";
                using var checkCmd = connection.CreateCommand();
                checkCmd.CommandText = checkQuery;
                checkCmd.Transaction = transaction as SqlTransaction;
                checkCmd.Parameters.Add(new SqlParameter("@dwb", item));

                var exists = Convert.ToInt32(await checkCmd.ExecuteScalarAsync(cancellationToken)) > 0;
                if (!exists) continue;

                // Check if fully uploaded (both REQUEST_DATE and SHIPMENT_ID are not null)
                var fullyUploadedQuery = "SELECT COUNT(1) FROM CCP_SHIPMENT_UPLOAD WHERE DWBNO = @dwb AND REQUEST_DATE IS NOT NULL AND SHIPMENT_ID IS NOT NULL";
                using var fullyUploadedCmd = connection.CreateCommand();
                fullyUploadedCmd.CommandText = fullyUploadedQuery;
                fullyUploadedCmd.Transaction = transaction as SqlTransaction;
                fullyUploadedCmd.Parameters.Add(new SqlParameter("@dwb", item));

                var fullyUploaded = Convert.ToInt32(await fullyUploadedCmd.ExecuteScalarAsync(cancellationToken)) > 0;
                if (fullyUploaded) continue; // Skip - already in shipment process

                // Check if partially uploaded (REQUEST_DATE not null, SHIPMENT_ID is null)
                var partiallyUploadedQuery = "SELECT COUNT(1) FROM CCP_SHIPMENT_UPLOAD WHERE DWBNO = @dwb AND REQUEST_DATE IS NOT NULL AND SHIPMENT_ID IS NULL";
                using var partiallyUploadedCmd = connection.CreateCommand();
                partiallyUploadedCmd.CommandText = partiallyUploadedQuery;
                partiallyUploadedCmd.Transaction = transaction as SqlTransaction;
                partiallyUploadedCmd.Parameters.Add(new SqlParameter("@dwb", item));

                var partiallyUploaded = Convert.ToInt32(await partiallyUploadedCmd.ExecuteScalarAsync(cancellationToken)) > 0;

                if (req.IsUpdate)
                {
                    if (partiallyUploaded)
                    {
                        // Update existing record with SHIPMENT_ID
                        var updateQuery = @"UPDATE CCP_SHIPMENT_UPLOAD SET SHIPMENT_ID=@shipmentId, 
                                            MODIFIED_USER=@userId, MODIFIED_DATE=GETDATE() 
                                            WHERE DWBNO=@dwb AND SHIPMENT_ID IS NULL AND REQUEST_DATE IS NOT NULL";
                        using var updateCmd = connection.CreateCommand();
                        updateCmd.CommandText = updateQuery;
                        updateCmd.Transaction = transaction as SqlTransaction;
                        updateCmd.Parameters.Add(new SqlParameter("@dwb", item));
                        updateCmd.Parameters.Add(new SqlParameter("@shipmentId", req.ShipmentId ?? ""));
                        updateCmd.Parameters.Add(new SqlParameter("@userId", req.UserId ?? ""));

                        var affected = await updateCmd.ExecuteNonQueryAsync(cancellationToken);
                        if (affected > 0) updated++;
                    }
                    else if (!partiallyUploaded)
                    {
                        // Insert new record with both REQUEST_DATE and SHIPMENT_ID
                        var insertQuery = @"INSERT INTO CCP_SHIPMENT_UPLOAD(DWBNO, REQUEST_DATE, SHIPMENT_ID, CREATE_USER, CREATE_DATE, MODIFIED_USER, MODIFIED_DATE)
                                            VALUES(@dwb, @requestDate, @shipmentId, @userId, GETDATE(), @userId, GETDATE())";
                        using var insertCmd = connection.CreateCommand();
                        insertCmd.CommandText = insertQuery;
                        insertCmd.Transaction = transaction as SqlTransaction;
                        insertCmd.Parameters.Add(new SqlParameter("@dwb", item));
                        insertCmd.Parameters.Add(new SqlParameter("@requestDate", req.RequestDate ?? ""));
                        insertCmd.Parameters.Add(new SqlParameter("@shipmentId", req.ShipmentId ?? ""));
                        insertCmd.Parameters.Add(new SqlParameter("@userId", req.UserId ?? ""));

                        var affected = await insertCmd.ExecuteNonQueryAsync(cancellationToken);
                        if (affected > 0) updated++;
                    }
                }
                else
                {
                    // Request mode - insert only if not already requested
                    if (!partiallyUploaded)
                    {
                        var insertQuery = @"INSERT INTO CCP_SHIPMENT_UPLOAD(DWBNO, REQUEST_DATE, CREATE_USER, CREATE_DATE)
                                            VALUES(@dwb, @requestDate, @userId, GETDATE())";
                        using var insertCmd = connection.CreateCommand();
                        insertCmd.CommandText = insertQuery;
                        insertCmd.Transaction = transaction as SqlTransaction;
                        insertCmd.Parameters.Add(new SqlParameter("@dwb", item));
                        insertCmd.Parameters.Add(new SqlParameter("@requestDate", req.RequestDate ?? ""));
                        insertCmd.Parameters.Add(new SqlParameter("@userId", req.UserId ?? ""));

                        var affected = await insertCmd.ExecuteNonQueryAsync(cancellationToken);
                        if (affected > 0) inserted++;
                    }
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return new { inserted, updated };
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}
