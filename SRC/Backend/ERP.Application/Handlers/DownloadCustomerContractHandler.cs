using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class DownloadCustomerContractHandler
    : IRequestHandler<DownloadCustomerContractQuery, byte[]>
    {
        private readonly ERPContext _db;

        public DownloadCustomerContractHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<byte[]> Handle(
            DownloadCustomerContractQuery request,
            CancellationToken ct)
        {
            string sql = $@"
            SELECT FILE_PATH
            FROM CUSTOMER_CONTRACT_MASTER_NEW
            WHERE CUSTOMER_CODE='{request.CustomerCode}'
              AND CONTRACT_NO='{request.ContractNo}'";

            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            using var rdr = await cmd.ExecuteReaderAsync(ct);

            if (!rdr.Read())
                throw new Exception("Validation : File Not Found!");

            string path = rdr["FILE_PATH"].ToString();

            if (!File.Exists(path))
                throw new Exception("Validation : File Missing from disk");

            return await File.ReadAllBytesAsync(path, ct);
        }
    }
}
