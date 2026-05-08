using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class GetDepartmentDiscussionDetailsHandler
    : IRequestHandler<GetDepartmentDiscussionDetailsQuery, DynamicTableResponse>
    {
        private readonly ERPContext _context;

        public GetDepartmentDiscussionDetailsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<DynamicTableResponse> Handle(GetDepartmentDiscussionDetailsQuery request, CancellationToken cancellationToken)
        {
            var dt = new DataTable();

            using var conn = _context.Database.GetDbConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = "Sp_Dpt_DisscussionPoints";
            cmd.CommandType = CommandType.StoredProcedure;

            var param = cmd.CreateParameter();
            param.ParameterName = "@Dpt";
            param.Value = request.Dept;
            cmd.Parameters.Add(param);

            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            dt.Load(reader);

            var response = new DynamicTableResponse();

            if (dt.Rows.Count == 0)
                return response;

            response.Columns = dt.Columns
                .Cast<DataColumn>()
                .Select(c => c.ColumnName)
                .ToList();

            foreach (DataRow row in dt.Rows)
            {
                response.Rows.Add(
                    row.ItemArray
                       .Select(x => x?.ToString() ?? "")
                       .ToList()
                );
            }

            return response;
        }
    }
}
