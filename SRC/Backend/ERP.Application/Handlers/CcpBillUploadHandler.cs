using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers;

public class GetCcpUploadCustomersHandler : IRequestHandler<GetCcpUploadCustomersQuery, List<CcpBillUploadCustomer>>
{
    public Task<List<CcpBillUploadCustomer>> Handle(GetCcpUploadCustomersQuery request, CancellationToken cancellationToken)
    {
        var customers = new List<CcpBillUploadCustomer>
        {
            new() { Id = "111220", Text = "111220 > TATA MOTORS LTD - CCP LUKHNOW > 09AAACT2727Q1ZU" },
            new() { Id = "111244", Text = "111244 > TATA MOTORS LTD - (CCP MILK RUN) > 27AAACT2727Q1ZW" },
            new() { Id = "111245", Text = "111245 > TATA MOTORS LTD - (CCP DHARWAD) > 29AAACT2727Q1ZS" },
            new() { Id = "111246", Text = "111246 > TATA MOTORS LTD - (CCP JAMSHEDPUR) > 20AAACT2727Q1ZA" },
            new() { Id = "111247", Text = "111247 > TATA MOTORS LTD - (CCP PANTNAGAR) > 05AAACT2727Q1Z2" },
            new() { Id = "111254", Text = "111254 > TATA MOTORS PASSENGER VEHICLES LIMITED - (CCP AHMEDABAD) > 24AAHCT8301P1ZZ" },
            new() { Id = "111350", Text = "111350 > TATA PASSENGER ELECTRIC MOBILITY LIMITED - (CCP SND) > 24AAJCT0763F1ZG" }
        };

        return Task.FromResult(customers);
    }
}

public class GetCcpPendingInvoicesHandler : IRequestHandler<GetCcpPendingInvoicesQuery, List<CcpPendingInvoice>>
{
    private readonly ERPContext _context;

    public GetCcpPendingInvoicesHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<CcpPendingInvoice>> Handle(GetCcpPendingInvoicesQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            string custCode = request.CustomerFull.Length >= 6 ? request.CustomerFull.Substring(0, 6) : request.CustomerFull;

            var invoices = new List<CcpPendingInvoice>();
            var query = @"SELECT GROUPINVNUMBER AS INV_NO, CAST(INVOICEDATE AS DATE) AS INV_DATE, BILLAMOUNT
                          FROM BillHeader B
                          WHERE NOT EXISTS (SELECT 1 FROM CCP_BILL_UPLOAD C WHERE B.GROUPINVNUMBER=C.GROUP_INV_NO)
                          AND B.Branch = @branch AND B.CustomerCode = @custCode";

            using var command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.Add(new SqlParameter("@branch", request.Branch));
            command.Parameters.Add(new SqlParameter("@custCode", custCode));

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                invoices.Add(new CcpPendingInvoice
                {
                    InvNo = reader["INV_NO"].ToString(),
                    InvDate = reader["INV_DATE"].ToString(),
                    BillAmount = reader.GetDecimal(reader.GetOrdinal("BILLAMOUNT"))
                });
            }

            return invoices;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class UploadCcpBillHandler : IRequestHandler<UploadCcpBillCommand, object>
{
    private readonly ERPContext _context;

    public UploadCcpBillHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<object> Handle(UploadCcpBillCommand request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            var req = request.Request;
            int uploaded = 0;

            foreach (var inv in req.Invoices)
            {
                var checkQuery = "SELECT COUNT(1) FROM CCP_BILL_UPLOAD WHERE GROUP_INV_NO=@inv";
                using var checkCmd = connection.CreateCommand();
                checkCmd.CommandText = checkQuery;
                checkCmd.Transaction = transaction as SqlTransaction;
                checkCmd.Parameters.Add(new SqlParameter("@inv", inv));

                var exists = Convert.ToInt32(await checkCmd.ExecuteScalarAsync(cancellationToken)) > 0;
                if (exists) continue;

                var insertQuery = @"INSERT INTO CCP_BILL_UPLOAD(GROUP_INV_NO, UPLOAD_DATE, AUD_USER, STATUS, REMARKS)
                                    VALUES(@inv, @uploadDate, @userId, @status, @remarks)";

                using var insertCmd = connection.CreateCommand();
                insertCmd.CommandText = insertQuery;
                insertCmd.Transaction = transaction as SqlTransaction;
                insertCmd.Parameters.Add(new SqlParameter("@inv", inv));
                insertCmd.Parameters.Add(new SqlParameter("@uploadDate", req.UploadDate ?? ""));
                insertCmd.Parameters.Add(new SqlParameter("@userId", req.UserId ?? ""));
                insertCmd.Parameters.Add(new SqlParameter("@status", req.Status ?? ""));
                insertCmd.Parameters.Add(new SqlParameter("@remarks", req.Remarks ?? ""));

                await insertCmd.ExecuteNonQueryAsync(cancellationToken);
                uploaded++;
            }

            await transaction.CommitAsync(cancellationToken);
            return new { success = true, uploaded };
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
