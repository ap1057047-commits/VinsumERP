using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class GetNewScheduleCodeHandler : IRequestHandler<GetNewScheduleCodeQuery, NewScheduleCodeDto>
    {
        private readonly ERPContext _context;

        public GetNewScheduleCodeHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<NewScheduleCodeDto> Handle(GetNewScheduleCodeQuery request, CancellationToken cancellationToken)
        {
            var sql = "SELECT dbo.[GetScheduleCode](@nature) AS NewCode";
            var dt = await GetDataTableWithParamsAsync(sql, cancellationToken, new SqlParameter("@nature", request.Nature));
            var code = dt.Rows.Count > 0 ? dt.Rows[0]["NewCode"]?.ToString() : null;

            return new NewScheduleCodeDto { Code = code };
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
