using System.Threading;
using System.Threading.Tasks;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class UpdateCCPPONumberCommandHandler : IRequestHandler<UpdateCCPPONumberCommand, bool>
{
    private readonly ERPContext _context;

    public UpdateCCPPONumberCommandHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateCCPPONumberCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.InvoiceNo) || string.IsNullOrWhiteSpace(request.PoNumber))
        {
            return false;
        }

        var invoiceNoParam = new SqlParameter("@InvoiceNo", request.InvoiceNo.Trim());
        var poNumberParam = new SqlParameter("@PoNumber", request.PoNumber.Trim());

        // Update PO Number in BILLHEADER table
        const string updateSql = @"
            UPDATE BILLHEADER
            SET CUSTOMERREF = @PoNumber,
                MODIFIEDON = GETDATE()
            WHERE CAST(GROUPINVNUMBER AS VARCHAR(50)) = @InvoiceNo
               OR BRANCH + '-' + CAST(BRANCHINVNUMBER AS VARCHAR(50)) = @InvoiceNo";

        var connection = _context.Database.GetDbConnection();
        var wasConnectionClosed = connection.State == System.Data.ConnectionState.Closed;

        if (wasConnectionClosed)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = updateSql;
            command.Parameters.Add(invoiceNoParam);
            command.Parameters.Add(poNumberParam);

            var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
            return rowsAffected > 0;
        }
        finally
        {
            if (wasConnectionClosed)
            {
                await connection.CloseAsync();
            }
        }
    }
}

