using ERP.Application.Helpers;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class GetCmdSirReportHandler : IRequestHandler<GetCmdSirReportQuery, DataTable>
    {
        private readonly ERPContext _context;

        public GetCmdSirReportHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<DataTable> Handle(GetCmdSirReportQuery request, CancellationToken cancellationToken)
        {
            var sql = CmdSirSqlBuilder.Build(request.ReportType);

            var dt = new DataTable();

            using var conn = _context.Database.GetDbConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = sql;
            cmd.CommandTimeout = 300;

            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            dt.Load(reader);

            return dt;
        }
    }
}
