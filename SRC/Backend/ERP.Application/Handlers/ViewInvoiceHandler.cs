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
    public class ViewInvoiceHandler :
    IRequestHandler<ViewInvoiceQuery, object>
    {
        private readonly ERPContext _db;
        public ViewInvoiceHandler(ERPContext db) => _db = db;

        public async Task<object> Handle(
            ViewInvoiceQuery req, CancellationToken ct)
        {
            string sql = @$"
            SELECT DWBNO,InvoiceNo,ImageType,FilePath
            FROM InvoiceUpload
            WHERE DWBNO='{req.DwbNo}'
              AND InvoiceNo='{req.InvoiceNo}'";

            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            using var rd = await cmd.ExecuteReaderAsync(ct);

            if (!rd.Read())
                return "Validation : No Data Found!";

            string type = rd["ImageType"].ToString();
            string path = rd["FilePath"].ToString();

            if (type.ToUpper() == ".PDF")
                return File.ReadAllBytes(path);

            string base64 =
                Convert.ToBase64String(
                    await File.ReadAllBytesAsync(path, ct));

            return $"data:image;base64,{base64}";
        }
    }
}
