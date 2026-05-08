using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class GetBillDashboardQueryHandler
        : IRequestHandler<GetBillDashboardQuery, ApiResponseDto<List<BillDashboardTableDto>>>
    {
        private readonly ERPContext _context;

        public GetBillDashboardQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<BillDashboardTableDto>>> Handle(GetBillDashboardQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var tables = new List<BillDashboardTableDto>();

                using var conn = new SqlConnection(
                    _context.Database.GetConnectionString());

                using var cmd = new SqlCommand("ProcCMDSirMiscReports", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                using var da = new SqlDataAdapter(cmd);
                var ds = new DataSet();

                await Task.Run(() => da.Fill(ds), cancellationToken);

                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    var dt = ds.Tables[i];

                    if (dt.Rows.Count > 0)
                    {
                        tables.Add(MapTable(dt, i));
                    }
                }

                return new ApiResponseDto<List<BillDashboardTableDto>>
                {
                    Success = true,
                    Data = tables
                };
            }
            catch (Exception ex)
            {
                var msg = ex.Message
                    .Replace("'", "")
                    .Replace("\"", "'")
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n");

                return new ApiResponseDto<List<BillDashboardTableDto>>
                {
                    Success = false,
                    Message = msg
                };
            }
        }

        private static BillDashboardTableDto MapTable(DataTable dt, int index)
        {
            var title = index switch
            {
                2 => "Outstanding Age Wise",
                1 => "Collection Age Wise",
                0 => "Total Delivered Un-Billed Report Age Wise",
                5 => "Total Un-Delivered Un-Billed Report Age Wise",
                4 => "Deduction",
                8 => "Re-Billed Credit Note",
                _ => $"Table {index}"
            };

            var table = new BillDashboardTableDto
            {
                Title = title
            };

            foreach (DataColumn col in dt.Columns)
                table.Columns.Add(col.ColumnName.Replace("_", " "));

            foreach (DataRow row in dt.Rows)
            {
                var r = new List<string>();
                foreach (var item in row.ItemArray)
                    r.Add(item?.ToString() ?? "");
                table.Rows.Add(r);
            }

            return table;
        }
    }
}
