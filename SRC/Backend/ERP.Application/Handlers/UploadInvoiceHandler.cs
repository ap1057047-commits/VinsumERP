using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class UploadInvoiceHandler :
    IRequestHandler<UploadInvoiceCommand, string>
    {
        private static readonly List<string> AllowedExt =
            new() { ".JPG", ".JPEG", ".JPE", ".BMP", ".GIF", ".PNG", ".PDF" };

        private readonly ERPContext _db;
        public UploadInvoiceHandler(ERPContext db) => _db = db;

        public async Task<string> Handle(
            UploadInvoiceCommand req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.DwbNo))
                return "Validation : Please enter DWB No!";

            if (string.IsNullOrEmpty(req.InvoiceNo))
                return "Validation : Please Select Invoice Number!";

            if (req.File == null || req.File.Length == 0)
                return "Validation : Please Select File!";

            string ext = Path.GetExtension(req.File.FileName).ToUpper();

            if (!AllowedExt.Contains(ext))
                return "Validation : Invalid File Type!";

            if (req.File.Length > 520_000)
                return "Validation : File Size should be less then 500kb!";

            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            using var tx = conn.BeginTransaction();

            try
            {
                //-----------------------------------------
                // GET FOLDER NAME
                //-----------------------------------------
                string folderSql = @$"
                SELECT FORMAT(DWB_DATE,'MMMyyyy') FOLDERNAME
                FROM DWB_DATA
                WHERE DWBNO = '{req.DwbNo}'";

                string folderName;

                using (var fcmd = conn.CreateCommand())
                {
                    fcmd.Transaction = tx;
                    fcmd.CommandText = folderSql;

                    var obj = await fcmd.ExecuteScalarAsync(ct);
                    if (obj == null)
                        return "Validation : Please Check Docket Number !!!";

                    folderName = obj.ToString();
                }

                //-----------------------------------------
                // CREATE FOLDER
                //-----------------------------------------
                string dir = $@"D:\VinsumERPInvoice\{folderName}\";
                Directory.CreateDirectory(dir);

                //-----------------------------------------
                // CHECK OLD RECORD
                //-----------------------------------------
                string chkSql = @$"
                SELECT ImageName, ImageType, filePath
                FROM InvoiceUpload
                WHERE DWBNO='{req.DwbNo}'
                  AND InvoiceNo='{req.InvoiceNo}'";

                string oldPath = null;
                string oldName = null;
                string oldType = null;

                using (var chkCmd = conn.CreateCommand())
                {
                    chkCmd.Transaction = tx;
                    chkCmd.CommandText = chkSql;

                    using var rd = await chkCmd.ExecuteReaderAsync(ct);

                    if (rd.Read())
                    {
                        oldName = rd["ImageName"].ToString();
                        oldType = rd["ImageType"].ToString();
                        oldPath = rd["filePath"].ToString();
                    }
                }

                //-----------------------------------------
                // SAVE HISTORY & MOVE OLD FILE
                //-----------------------------------------
                if (!string.IsNullOrEmpty(oldPath))
                {
                    string histSql = @$"
                    INSERT INTO InvoiceUpload_History
                    SELECT DWBNO,INVOICENO,ImageType,ImageName,
                           CreatedBy,CreatedDate,ModifyBy,ModifyDate,
                           'D:\VinsumERPInvoice\HISTORY\{oldName}{oldType}'
                    FROM InvoiceUpload
                    WHERE DWBNO='{req.DwbNo}'
                      AND InvoiceNo='{req.InvoiceNo}'";

                    await Exec(conn, tx, histSql);

                    Directory.CreateDirectory(@"D:\VinsumERPInvoice\HISTORY\");

                    if (File.Exists(oldPath))
                    {
                        File.Move(
                            oldPath,
                            $@"D:\VinsumERPInvoice\HISTORY\{oldName}{oldType}",
                            true);
                    }

                    string updSql = @$"
                    UPDATE InvoiceUpload
                    SET ImageType='{ext}',
                        ModifyBy='{req.UserCode}',
                        ModifyDate=GETDATE(),
                        filePath='{dir}{req.DwbNo}_{req.InvoiceNo}{ext}'
                    WHERE DWBNO='{req.DwbNo}'
                      AND InvoiceNo='{req.InvoiceNo}'";

                    await Exec(conn, tx, updSql);
                }
                //-----------------------------------------
                // INSERT NEW
                //-----------------------------------------
                else
                {
                    string insSql = @$"
                    INSERT INTO InvoiceUpload
                    (DWBNO,INVOICENO,ImageType,ImageName,
                     CreatedBy,CreatedDate,filepath)
                    VALUES
                    ('{req.DwbNo}','{req.InvoiceNo}',
                     '{ext}','{req.DwbNo}',
                     '{req.UserCode}',GETDATE(),
                     '{dir}{req.DwbNo}_{req.InvoiceNo}{ext}')";

                    await Exec(conn, tx, insSql);
                }

                //-----------------------------------------
                // SAVE FILE
                //-----------------------------------------
                using var fs =
                    new FileStream(
                        $@"{dir}{req.DwbNo}_{req.InvoiceNo}{ext}",
                        FileMode.Create);

                await req.File.CopyToAsync(fs, ct);

                tx.Commit();
                return "Success";
            }
            catch (Exception ex)
            {
                tx.Rollback();
                return "Error : " + ex.Message;
            }
        }

        static async Task Exec(
            DbConnection conn,
            DbTransaction tx,
            string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = sql;
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
