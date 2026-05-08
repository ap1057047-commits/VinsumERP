using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using ERP.Application.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ERP.Application.Handlers
{
    public class GetDaywiseConnectivityDataHandler : IRequestHandler<GetDaywiseConnectivityDataQuery, DaywiseConnectivityResponse>
    {
        private readonly ERPContext _context;

        public GetDaywiseConnectivityDataHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<DaywiseConnectivityResponse> Handle(GetDaywiseConnectivityDataQuery query, CancellationToken cancellationToken)
        {
            var req = query.Request;
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var dt = new DataTable();
                using (var cmd = connection.CreateCommand())
                using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                {
                    if ((req?.Type ?? "") == "Hub")
                    {
                        cmd.CommandText = "EXEC SP_HUB_CNCTYVTY_DATA_R1 @fromDt, @toDt";
                    }
                    else
                    {
                        cmd.CommandText = "EXEC SP_CNCTYVTY_DATA_R1 @fromDt, @toDt";
                    }

                    cmd.Parameters.Add(new SqlParameter("@fromDt", req?.FromDate ?? string.Empty));
                    cmd.Parameters.Add(new SqlParameter("@toDt", req?.ToDate ?? string.Empty));

                    adapter.Fill(dt);
                }

                var columns = new List<string>();
                foreach (DataColumn c in dt.Columns) columns.Add(c.ColumnName);

                var rows = new List<Dictionary<string, object>>();
                foreach (DataRow r in dt.Rows)
                {
                    var d = new Dictionary<string, object>();
                    foreach (DataColumn c in dt.Columns)
                        d[c.ColumnName] = r[c] ?? null;
                    rows.Add(d);
                }

                return new DaywiseConnectivityResponse
                {
                    Columns = columns,
                    Rows = rows
                };
            }
            finally
            {
                if (!wasOpen) connection.Close();
            }
        }
    }
}
