using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers;

public class GetCcpDwbHandler : IRequestHandler<GetCcpDwbQuery, Dictionary<string, object>>
{
    private readonly ERPContext _context;

    public GetCcpDwbHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<Dictionary<string, object>> Handle(GetCcpDwbQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var result = new Dictionary<string, object>();

            // Get DWB data
            var dwbQuery = "SELECT TOP 1 * FROM DWB_DATA WHERE DWBNO = @dwb";
            using var dwbCmd = connection.CreateCommand();
            dwbCmd.CommandText = dwbQuery;
            dwbCmd.Parameters.Add(new SqlParameter("@dwb", request.DwbNo ?? ""));

            using (var reader = await dwbCmd.ExecuteReaderAsync(cancellationToken))
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    var row = new Dictionary<string, object>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    }
                    result["dwb"] = row;
                }
                else
                {
                    result["dwb"] = null;
                }
            }

            // Get payment basis lookup
            var basisQuery = "SELECT Code, Code + ' - ' + Description AS text FROM Booking_Basis_Mode WHERE IsActive='Y' ORDER BY Description";
            using var basisCmd = connection.CreateCommand();
            basisCmd.CommandText = basisQuery;

            var basisList = new List<object>();
            using (var reader = await basisCmd.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    basisList.Add(new { code = reader["Code"].ToString(), text = reader["text"].ToString() });
                }
            }
            result["paymentBasis"] = basisList;

            // Get product code lookup (simplified)
            var productQuery = "SELECT DISTINCT PRODUCT_CODE FROM DWB_DATA WHERE PRODUCT_CODE IS NOT NULL ORDER BY PRODUCT_CODE";
            using var productCmd = connection.CreateCommand();
            productCmd.CommandText = productQuery;

            var productList = new List<object>();
            using (var reader = await productCmd.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    var code = reader["PRODUCT_CODE"].ToString();
                    productList.Add(new { code, text = code });
                }
            }
            result["productCodes"] = productList;

            return result;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class UpdateCcpDocketHandler : IRequestHandler<UpdateCcpDocketCommand, object>
{
    private readonly ERPContext _context;

    public UpdateCcpDocketHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<object> Handle(UpdateCcpDocketCommand request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            var p = request.Payload;

            var updateQuery = @"UPDATE DWB_DATA SET
                                TOTAL_CHARGE = @totalAmount,
                                PAYMENT_TYPE = @paymentBasis,
                                BILL_CUSTOMER_CODE = @billingCode,
                                BillBrn = @billCustomerLocation,
                                PRODUCT_CODE = @productCode,
                                SERVICE_TYPE = @serviceType,
                                TOTAL_PCS = @totalPkgs,
                                ACTUALWEIGHT = @actualWeight,
                                CFT_WEIGHT = @cbmWeight,
                                CHARGABLE_WEIGHT = @chargedWeight,
                                RATE = @rate,
                                MODIFIED_BY = @userId,
                                MODIFIED_DATE = GETDATE()
                                WHERE DWBNO = @dwbNo";

            using var command = connection.CreateCommand();
            command.CommandText = updateQuery;
            command.Transaction = transaction as SqlTransaction;

            command.Parameters.Add(new SqlParameter("@dwbNo", p.DwbNo ?? ""));
            command.Parameters.Add(new SqlParameter("@bookingBranch", p.BookingBranch ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@bookingDate", p.BookingDate ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@productCode", p.ProductCode ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@serviceType", p.ServiceType ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@paymentBasis", p.PaymentBasis ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@paymentBy", p.PaymentBy ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@billCustomerLocation", p.BillCustomerLocation ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@totalAmount", p.TotalAmount ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@deliveryBranch", p.DeliveryBranch ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@pinCode", p.PinCode ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@consignorCode", p.ConsignorCode ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@consigneeCode", p.ConsigneeCode ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@billingCode", p.BillingCode ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@totalPkgs", p.TotalPkgs ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@actualWeight", p.ActualWeight ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@cbmWeight", p.CbmWeight ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@rate", p.Rate ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@chargedWeight", p.ChargedWeight ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter("@userId", p.UserId ?? ""));

            await command.ExecuteNonQueryAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return new { success = true };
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
