using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class GetAccountSchedulesByNatureHandler : IRequestHandler<GetAccountSchedulesByNatureQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _context;

        public GetAccountSchedulesByNatureHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetAccountSchedulesByNatureQuery request, CancellationToken cancellationToken)
        {
            var sql = @" SELECT A.SCHEDULE_CODE, A.SCHEDULE_DESC,  A.SCHEDULE_CODE AS ScheduleCode, A.STATUS IsActive,A.GL_NATURE,
                             ISNULL(E.UserName, ISNULL(A.update_by, A.ENTRY_BY)) Update_User, ISNULL(A.update_date, A.ENTRY_DATE) Update_Date
                          FROM FIN_GL_ACCOUNT_SCHEDULES A LEFT OUTER JOIN EmployeeMaster E ON ISNULL(A.update_by, A.ENTRY_BY)=E.UserCode 
                          WHERE A.GL_NATURE=@nature";

            var dt = await GetDataTableWithParamsAsync(sql, cancellationToken, new SqlParameter("@nature", request.Nature));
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

        private async Task<DataTable> GetDataTableWithParamsAsync(string sql, CancellationToken cancellationToken, params SqlParameter[] parameters)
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
