using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class BranchExpenseHandler :
        IRequestHandler<GetBranchExpenseReportQuery, List<Dictionary<string, object>>>,
        IRequestHandler<GetBranchExpenseDownloadQuery, (byte[] FileContent, string FileName)>
    {
        private readonly ERPContext _context;

        public BranchExpenseHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetBranchExpenseReportQuery request, CancellationToken cancellationToken)
        {
            string sql;
            if (string.Equals(request.Type, "Approved", StringComparison.OrdinalIgnoreCase))
            {
                sql = @"select Branch,sr_No [Request_No],Bill_No,FORMAT(Bill_Date,'dd-MMM-yyyy')[Bill_Date],Vendor_Name,format(Bill_Period_From,'dd-MMM-yyyy')[Bill_Period_From],format(Bill_Period_To,'dd-MMM-yyyy')[Bill_Period_To],Discription,Amount, FILE_PATH
            ,case when approval_status='R' then 'Rjected'
            when approval_status='A' then 'Approved' else 'Pending' end as [Approval_Status],
            Approved_By,Approved_Date,Remarks
            from Branch_Expense_Detail
            where Created_On between @fromDate and @toDate
            and Approved_By is not null and Approval_Status='A'
            order by Approved_Date";
            }
            else if (string.Equals(request.Type, "Rejected", StringComparison.OrdinalIgnoreCase))
            {
                sql = @"select Branch,sr_No [Request_No],Bill_No,Bill_Date,Vendor_Name,Bill_Period_From,Bill_Period_To,Discription,Amount, FILE_PATH
        ,case when approval_status='R' then 'Rjected'
        when approval_status='A' then 'Approved' else 'Pending' end as [Approval_Status],
        Approved_By,Approved_Date,Remarks
        from Branch_Expense_Detail
        where Created_On between @fromDate and @toDate
        and Approved_By is not null and Approval_Status='R'
        order by Approved_Date";
            }
            else if (string.Equals(request.Type, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                sql = @"select Branch,sr_No [Request_No],Bill_No,FORMAT(Bill_Date,'dd-MMM-yyyy')[Bill_Date],Vendor_Name,format(Bill_Period_From,'dd-MMM-yyyy')[Bill_Period_From],format(Bill_Period_To,'dd-MMM-yyyy')[Bill_Period_To],Discription,Amount, FILE_PATH
        ,case when approval_status='R' then 'Rjected'
        when approval_status='A' then 'Approved' else 'Pending' end as [Approval_Status],
        Approved_By,Approved_Date,Remarks
        from Branch_Expense_Detail
        where Created_On between @fromDate and @toDate
        and Approved_By is null and (Approval_Status is null or Approval_Status='P')
        order by Created_On";
            }
            else
            {
                sql = @"select Branch,sr_No [Request_No],Bill_No,FORMAT(Bill_Date,'dd-MMM-yyyy')[Bill_Date],Vendor_Name,format(Bill_Period_From,'dd-MMM-yyyy')[Bill_Period_From],format(Bill_Period_To,'dd-MMM-yyyy')[Bill_Period_To],Discription,Amount, FILE_PATH
    ,case when approval_status='R' then 'Rjected'
    when approval_status='A' then 'Approved' else 'Pending' end as [Approval_Status],
    Approved_By,Approved_Date,Created_By,Created_On [Requested_Date],Remarks
    from Branch_Expense_Detail
    where Created_On between @fromDate and @toDate
    order by Created_On";
            }

            var dt = await GetDataTableAsync(sql, cancellationToken,
                new SqlParameter("@fromDate", request.From),
                new SqlParameter("@toDate", request.To));

            var result = new List<Dictionary<string, object>>();
            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                }
                result.Add(dict);
            }
            return result;
        }

        public async Task<(byte[] FileContent, string FileName)> Handle(GetBranchExpenseDownloadQuery request, CancellationToken cancellationToken)
        {
            var sql = "select SR_NO,FILE_PATH from Branch_Expense_Detail WITH(NOLOCK) WHERE SR_NO=@srNo AND FILE_PATH IS NOT NULL";
            var dt = await GetDataTableAsync(sql, cancellationToken, new SqlParameter("@srNo", request.SrNo));

            if (dt.Rows.Count == 0)
                throw new FileNotFoundException("Record not found");

            var path = dt.Rows[0]["FILE_PATH"]?.ToString() ?? string.Empty;
            path = path.Replace("\\\\", "\\");

            var attempted = new List<string> { path };

            // 1) If path is an HTTP/HTTPS URL, try download
            if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || path.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                using var http = new System.Net.Http.HttpClient();
                try
                {
                    using var resp = await http.GetAsync(path, cancellationToken);
                    if (resp.IsSuccessStatusCode)
                    {
                        var bytes = await resp.Content.ReadAsByteArrayAsync(cancellationToken);
                        // try to get filename from headers, otherwise from URL
                        string fileName = null;
                        if (resp.Content.Headers?.ContentDisposition != null)
                        {
                            fileName = resp.Content.Headers.ContentDisposition.FileName?.Trim('"');
                        }
                        if (string.IsNullOrWhiteSpace(fileName))
                        {
                            try { fileName = Path.GetFileName(new Uri(path).LocalPath); } catch { fileName = $"attachment-{request.SrNo}"; }
                        }
                        return (bytes, fileName);
                    }
                }
                catch (Exception)
                {
                    // fall through to other attempts
                }
            }

            // 2) If it's a local/relative path, try a few likely locations
            string Normalize(string p) => p?.TrimStart('~', '/', '\\') ?? string.Empty;

            var candidates = new List<string>();
            if (Path.IsPathRooted(path))
            {
                candidates.Add(path);
            }
            else
            {
                var cwd = Directory.GetCurrentDirectory();
                candidates.Add(Path.Combine(cwd, Normalize(path)));
                candidates.Add(Path.Combine(cwd, "wwwroot", Normalize(path)));
                candidates.Add(Path.Combine(cwd, "Public", Normalize(path)));
            }

            foreach (var c in candidates)
            {
                attempted.Add(c);
                try
                {
                    if (File.Exists(c))
                    {
                        var fileBytes = await File.ReadAllBytesAsync(c, cancellationToken);
                        var fileName = Path.GetFileName(c);
                        return (fileBytes, fileName);
                    }
                }
                catch (Exception)
                {
                    // ignore individual attempt failures
                }
            }

            // 3) If still not found, return a helpful message listing attempted paths
            throw new FileNotFoundException($"File not found. Tried: {string.Join("; ", attempted)}");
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
    }
}
