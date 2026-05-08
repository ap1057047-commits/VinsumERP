using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.Commands;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetApprovalReportHandler : IRequestHandler<GetApprovalReportQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _context;

        public GetApprovalReportHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetApprovalReportQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var sql = @"select App_No,convert(varchar,App_date,106) date, UserName,Department,CONVERT(varchar, Time_In, 108) AS intime,CONVERT(varchar, Time_Out, 108) AS outtime,
                    ARS.Reason,Reporting_Mgr L1_Approved_Code,
                    CASE WHEN L1_Approved_Date IS NULL AND STATUS IS NULL THEN 'Pending' WHEN L1_Approved_Date IS NOT NULL 
                    THEN 'Approved' WHEN STATUS='N' THEN 'Rejected' END[L1_Approved_Status],L2_Approved_Code = 61080,
                    CASE WHEN L2_Approved_Date IS NULL 
                    AND STATUS IS NULL THEN 'Pending' WHEN L1_Approved_Date IS NOT NULL  THEN 'Approved'   WHEN STATUS='N' THEN 'Rejected' END[L2_Approved_Status]
                    FROM ARS JOIN EmployeeMaster EM ON EM.EMPLID = ARS.E_Code 
                    where App_date between @fromDate and @toDate order by date asc";

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@fromDate", request.FromDate));
                    cmd.Parameters.Add(new SqlParameter("@toDate", request.ToDate));

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<Dictionary<string, object>>();
                    foreach (DataRow r in dt.Rows)
                    {
                        var obj = new Dictionary<string, object>();
                        foreach (DataColumn c in dt.Columns)
                        {
                            obj[c.ColumnName] = r[c.ColumnName];
                        }
                        list.Add(obj);
                    }
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class GetPendingApprovalsHandler : IRequestHandler<GetPendingApprovalsQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _context;

        public GetPendingApprovalsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetPendingApprovalsQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var sql = @"select App_No, UserName,Department,CONVERT(varchar,App_date,106) date,CONVERT(varchar, Time_In, 108) AS intime,CONVERT(varchar, Time_Out, 108) AS outtime,
                    ARS.Reason,Reporting_Mgr L1_Approved_Code,
                    CASE WHEN L1_Approved_Date IS NULL AND STATUS IS NULL THEN 'Pending' WHEN L1_Approved_Date IS NOT NULL 
                    THEN 'Approved' WHEN STATUS='N' THEN 'Rejected' END[L1_Approved_Status],L2_Approved_Code = 61080,
                    CASE WHEN L2_Approved_Date IS NULL 
                    AND STATUS IS NULL THEN 'Pending' WHEN L1_Approved_Date IS NOT NULL  THEN 'Approved'   WHEN STATUS='N' THEN 'Rejected' END[L2_Approved_Status]
                    FROM ARS JOIN EmployeeMaster EM ON EM.EMPLID = ARS.E_Code 
                    WHERE ARS.L1_Approved_Date IS NOT NULL AND ARS.L2_Approved_Date IS NULL AND ARS.STATUS IS NULL";

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<Dictionary<string, object>>();
                    foreach (DataRow r in dt.Rows)
                    {
                        var obj = new Dictionary<string, object>();
                        foreach (DataColumn c in dt.Columns)
                        {
                            obj[c.ColumnName] = r[c.ColumnName];
                        }
                        list.Add(obj);
                    }
                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class ApproveHandler : IRequestHandler<ApproveCommand, bool>
    {
        private readonly ERPContext _context;

        public ApproveHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(ApproveCommand request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var sql = "UPDATE ARS SET L2_Approved_Date=GETDATE() WHERE App_No=@appNo";
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@appNo", request.AppNo));
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                    return true;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class RejectHandler : IRequestHandler<RejectCommand, bool>
    {
        private readonly ERPContext _context;

        public RejectHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(RejectCommand request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var sql = "UPDATE ARS SET STATUS='N' WHERE App_No=@appNo";
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@appNo", request.AppNo));
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                    return true;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }
}
