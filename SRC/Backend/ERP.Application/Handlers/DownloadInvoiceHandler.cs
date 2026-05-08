//using ERP.Application.Queries;
//using ERP.Infrastructure.Data;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ERP.Application.Handlers
//{
//    public class DownloadInvoiceHandler
//    : IRequestHandler<DownloadInvoiceQuery, byte[]>
//    {
//        private readonly ERPContext _dbContext;

//        public DownloadInvoiceHandler(ERPContext dbContext)
//        {
//            _dbContext = dbContext;
//        }

//        public async Task<byte[]?> Handle(
//        DownloadInvoiceQuery request,
//        CancellationToken ct)
//        {
//            const string sql = @"
//        SELECT FilePath
//        FROM InvoiceUpload
//        WHERE DWBNO = @DwbNo
//          AND InvoiceNo = @InvoiceNo";

//            await using var connection = _dbContext.Database.GetDbConnection();
//            await connection.OpenAsync(ct);

//            await using var command = connection.CreateCommand();
//            command.CommandText = sql;

//            var p1 = command.CreateParameter();
//            p1.ParameterName = "@DwbNo";
//            p1.Value = request.DwbNo;

//            var p2 = command.CreateParameter();
//            p2.ParameterName = "@InvoiceNo";
//            p2.Value = request.InvoiceNo;

//            command.Parameters.Add(p1);
//            command.Parameters.Add(p2);

//            string? filePath = null;

//            await using var reader = await command.ExecuteReaderAsync(ct);
//            if (await reader.ReadAsync(ct))
//            {
//                filePath = reader["FilePath"]?.ToString();
//            }

//            if (string.IsNullOrWhiteSpace(filePath))
//                return null;

//            if (!File.Exists(filePath))
//                return null;

//            return await File.ReadAllBytesAsync(filePath, ct);
//        }
//    }
//}


using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class DownloadInvoiceHandler : IRequestHandler<DownloadInvoiceQuery, byte[]>
    {
        private readonly ERPContext _dbContext;

        public DownloadInvoiceHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        // FIX: byte[] ke aage se '?' hataya aur parameter ka naam 'cancellationToken' kiya
        public async Task<byte[]> Handle(DownloadInvoiceQuery request, CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT FilePath
                FROM InvoiceUpload
                WHERE DWBNO = @DwbNo
                  AND InvoiceNo = @InvoiceNo";

            try
            {
                await using var connection = _dbContext.Database.GetDbConnection();
                await connection.OpenAsync(cancellationToken);

                await using var command = connection.CreateCommand();
                command.CommandText = sql;

                var p1 = command.CreateParameter();
                p1.ParameterName = "@DwbNo";
                p1.Value = request.DwbNo ?? (object)DBNull.Value;

                var p2 = command.CreateParameter();
                p2.ParameterName = "@InvoiceNo";
                p2.Value = request.InvoiceNo ?? (object)DBNull.Value;

                command.Parameters.Add(p1);
                command.Parameters.Add(p2);

                string? filePath = null;

                await using var reader = await command.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    filePath = reader["FilePath"]?.ToString();
                }

                // FIX: Agar file nahi milti toh null ki jagah empty array return hoga
                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                {
                    return Array.Empty<byte>();
                }

                return await File.ReadAllBytesAsync(filePath, cancellationToken);
            }
            catch (Exception)
            {
                // Kisi bhi error ki surat mein empty array return karein taaki crash na ho
                return Array.Empty<byte>();
            }
        }
    }
}
