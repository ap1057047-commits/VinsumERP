using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text;

namespace ERP.Application.Handlers
{
    public class BranchPaymentHandler :
        IRequestHandler<GetPaymentZonesQuery, List<string>>,
        IRequestHandler<GetPaymentBranchesQuery, List<Dictionary<string, string>>>,
        IRequestHandler<GetPendingPaymentsQuery, List<Dictionary<string, object>>>,
        IRequestHandler<ApprovePaymentCommand, ApproveResponse>,
        IRequestHandler<RejectPaymentCommand, ApproveResponse>,
        IRequestHandler<GetPaymentReportQuery, List<Dictionary<string, object>>>,
        IRequestHandler<ExportPaymentReportCommand, BranchPaymentExportResponse>
    {
        private readonly ERPContext _context;

        public BranchPaymentHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<string>> Handle(GetPaymentZonesQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT DISTINCT NEW_ZONE as VAL FROM BRANCH_MASTER WHERE NEW_ZONE IS NOT NULL AND ISACTIVE='Y' ORDER BY 1";
            var dt = await GetDataTableAsync(sql, cancellationToken);
            var list = new List<string>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(r["VAL"]?.ToString() ?? "");
            }
            return list;
        }

        public async Task<List<Dictionary<string, string>>> Handle(GetPaymentBranchesQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT BRANCH_CODE as VAL, BRANCH_CODE +' > '+BRANCH_NAME as TEXT FROM BRANCH_MASTER WHERE ISACTIVE='Y' ";
            if (!string.IsNullOrWhiteSpace(request.Zone))
            {
                sql += " AND NEW_ZONE=@zone ";
            }
            sql += " ORDER BY 1";

            var dt = string.IsNullOrWhiteSpace(request.Zone)
                ? await GetDataTableAsync(sql, cancellationToken)
                : await GetDataTableAsync(sql, cancellationToken, new SqlParameter("@zone", request.Zone));

            var list = new List<Dictionary<string, string>>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new Dictionary<string, string>
                {
                    { "value", r["VAL"]?.ToString() ?? "" },
                    { "label", r["TEXT"]?.ToString() ?? "" }
                });
            }
            return list;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetPendingPaymentsQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT REQUEST_NO, A.BRANCH, CONCAT(B.GL_ACCOUNT_CODE,' > ',B.GL_ACCOUNT_DESC) ACCOUNT_DESCRIPTION,
                        FORMAT(A.FROM_DATE,'dd-MMM-yyyy') FROM_DATE, FORMAT(A.TO_DATE,'dd-MMM-yyyy') TO_DATE,
                        A.NARRATION, A.VENDOR_NAME, A.AMOUNT, A.CREATED_BY, FORMAT(A.CREATED_ON,'dd-MMM-yyyy') CREATED_ON
                        FROM BRANCH_PAYMENT_REQUEST A
                        JOIN FIN_GL_ACCOUNTS B ON (A.ACCOUNT_DESCRIPTION=B.GL_ACCOUNT_CODE)
                        WHERE ISNULL(A.APPROVED_STATUS,'P')='P'
                        ORDER BY A.CREATED_ON DESC";

            var dt = await GetDataTableAsync(sql, cancellationToken);
            return DataTableToList(dt);
        }

        public async Task<ApproveResponse> Handle(ApprovePaymentCommand request, CancellationToken cancellationToken)
        {
            var sql = "UPDATE BRANCH_PAYMENT_REQUEST SET APPROVED_STATUS='A', APPROVED_BY=@modifiedBy, APPROVED_ON=GETDATE() WHERE REQUEST_NO=@requestNo";
            await ExecuteNonQueryAsync(sql, cancellationToken,
                new SqlParameter("@modifiedBy", request.ModifiedBy ?? string.Empty),
                new SqlParameter("@requestNo", request.RequestNo));
            return new ApproveResponse { success = true };
        }

        public async Task<ApproveResponse> Handle(RejectPaymentCommand request, CancellationToken cancellationToken)
        {
            var sql = "UPDATE BRANCH_PAYMENT_REQUEST SET APPROVED_STATUS='R', APPROVED_BY=@modifiedBy, APPROVED_ON=GETDATE() WHERE REQUEST_NO=@requestNo";
            await ExecuteNonQueryAsync(sql, cancellationToken,
                new SqlParameter("@modifiedBy", request.ModifiedBy ?? string.Empty),
                new SqlParameter("@requestNo", request.RequestNo));
            return new ApproveResponse { success = true };
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetPaymentReportQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT A.BRANCH, CONCAT(B.GL_ACCOUNT_CODE,' > ',B.GL_ACCOUNT_DESC) ACCOUNT_DESCRIPTION,
                        FORMAT(A.FROM_DATE,'dd-MMM-yyyy') FROM_DATE, FORMAT(A.TO_DATE,'dd-MMM-yyyy') TO_DATE,
                        A.NARRATION, A.VENDOR_NAME, A.AMOUNT,
                        CASE WHEN A.APPROVED_STATUS='A' THEN 'Approved' WHEN A.APPROVED_STATUS='P' THEN 'Pending' WHEN A.APPROVED_STATUS='R' THEN 'Rejected' END [Status],
                        A.CREATED_BY, FORMAT(A.CREATED_ON,'dd-MMM-yyyy') CREATED_ON, A.APPROVED_BY
                        FROM BRANCH_PAYMENT_REQUEST A
                        JOIN FIN_GL_ACCOUNTS B ON (A.ACCOUNT_DESCRIPTION=B.GL_ACCOUNT_CODE)
                        JOIN BRANCH_MASTER C ON (A.BRANCH=C.BRANCH_CODE)
                        WHERE FORMAT(A.CREATED_ON,'yyyy-MM-dd') between @fromDate and @toDate
                        AND C.BRANCH_CODE=CASE WHEN @branch='' THEN C.BRANCH_CODE ELSE @branch END
                        AND C.NEW_ZONE=CASE WHEN @zone='' THEN C.NEW_ZONE ELSE @zone END
                        ORDER BY A.CREATED_ON DESC";

            var dt = await GetDataTableAsync(sql, cancellationToken,
                new SqlParameter("@fromDate", request.From),
                new SqlParameter("@toDate", request.To),
                new SqlParameter("@branch", request.Branch),
                new SqlParameter("@zone", request.Zone));
            return DataTableToList(dt);
        }

        public async Task<BranchPaymentExportResponse> Handle(ExportPaymentReportCommand request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT A.BRANCH, CONCAT(B.GL_ACCOUNT_CODE,' > ',B.GL_ACCOUNT_DESC) ACCOUNT_DESCRIPTION,
                        FORMAT(A.FROM_DATE,'dd-MMM-yyyy') FROM_DATE, FORMAT(A.TO_DATE,'dd-MMM-yyyy') TO_DATE,
                        A.NARRATION, A.VENDOR_NAME, A.AMOUNT,
                        CASE WHEN A.APPROVED_STATUS='A' THEN 'Approved' WHEN A.APPROVED_STATUS='P' THEN 'Pending' WHEN A.APPROVED_STATUS='R' THEN 'Rejected' END [Status],
                        A.CREATED_BY, FORMAT(A.CREATED_ON,'dd-MMM-yyyy') CREATED_ON, A.APPROVED_BY
                        FROM BRANCH_PAYMENT_REQUEST A
                        JOIN FIN_GL_ACCOUNTS B ON (A.ACCOUNT_DESCRIPTION=B.GL_ACCOUNT_CODE)
                        JOIN BRANCH_MASTER C ON (A.BRANCH=C.BRANCH_CODE)
                        WHERE FORMAT(A.CREATED_ON,'dd-MMM-yyyy') between @fromDate and @toDate
                        AND C.BRANCH_CODE=CASE WHEN @branch='' THEN C.BRANCH_CODE ELSE @branch END
                        AND C.NEW_ZONE=CASE WHEN @zone='' THEN C.NEW_ZONE ELSE @zone END
                        ORDER BY A.CREATED_ON DESC";

            var dt = await GetDataTableAsync(sql, cancellationToken,
                new SqlParameter("@fromDate", request.From),
                new SqlParameter("@toDate", request.To),
                new SqlParameter("@branch", request.Branch),
                new SqlParameter("@zone", request.Zone));

            var csv = DataTableToCsv(dt);
            var bytes = Encoding.UTF8.GetBytes(csv);

            return new BranchPaymentExportResponse
            {
                FileContent = bytes,
                FileName = "BranchPaymentReport.csv"
            };
        }

        private async Task<DataTable> GetDataTableAsync(string sql, CancellationToken cancellationToken, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;

            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    if (parameters != null)
                    {
                        foreach (var p in parameters) cmd.Parameters.Add(p);
                    }
                    if (!wasOpen) await conn.OpenAsync(cancellationToken);
                    using (var da = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                {
                    await conn.CloseAsync();
                }
            }

            return dt;
        }

        private async Task ExecuteNonQueryAsync(string sql, CancellationToken cancellationToken, params SqlParameter[] parameters)
        {
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;

            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    if (parameters != null)
                    {
                        foreach (var p in parameters) cmd.Parameters.Add(p);
                    }
                    if (!wasOpen) await conn.OpenAsync(cancellationToken);
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                {
                    await conn.CloseAsync();
                }
            }
        }

        private List<Dictionary<string, object>> DataTableToList(DataTable dt)
        {
            var list = new List<Dictionary<string, object>>();
            foreach (DataRow r in dt.Rows)
            {
                var obj = new Dictionary<string, object>();
                foreach (DataColumn c in dt.Columns) obj[c.ColumnName] = r[c.ColumnName];
                list.Add(obj);
            }
            return list;
        }

        private string DataTableToCsv(DataTable dt)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(dt.Columns[i].ColumnName);
            }
            sb.AppendLine();
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    var val = row[i]?.ToString() ?? string.Empty;
                    if (val.Contains(",") || val.Contains("\n") || val.Contains("\r") || val.Contains("\""))
                    {
                        val = "\"" + val.Replace("\"", "\"\"") + "\"";
                    }
                    sb.Append(val);
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
