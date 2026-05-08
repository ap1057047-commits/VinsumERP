using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class GetAccountNaturesHandler : IRequestHandler<GetAccountNaturesQuery, List<AccountNatureDto>>
    {
        private readonly ERPContext _context;

        public GetAccountNaturesHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<AccountNatureDto>> Handle(GetAccountNaturesQuery request, CancellationToken cancellationToken)
        {
            var sql = "SELECT ACCOUNT_NATURE, ACCOUNT_NATURE_DESC FROM FIN_GL_ACCOUNT_NATURE";
            var dt = await GetDataTableWithParamsAsync(sql, cancellationToken);
            var list = new List<AccountNatureDto>();

            // Add default item
            list.Add(new AccountNatureDto { Value = "0", Text = "Select" });

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new AccountNatureDto
                {
                    Value = r["ACCOUNT_NATURE"]?.ToString(),
                    Text = r["ACCOUNT_NATURE_DESC"]?.ToString()
                });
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
