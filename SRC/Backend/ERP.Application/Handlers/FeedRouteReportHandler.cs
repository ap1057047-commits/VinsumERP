using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using ERP.Application.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ERP.Application.Handlers
{
    public class GetFeedRouteReportDataHandler : IRequestHandler<GetFeedRouteReportDataQuery, FeedRouteReportResponse>
    {
        private readonly ERPContext _context;

        public GetFeedRouteReportDataHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<FeedRouteReportResponse> Handle(GetFeedRouteReportDataQuery query, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var dt = new DataTable();
                using (var cmd = connection.CreateCommand())
                using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                {
                    cmd.CommandText = @"SELECT TCS_No, convert(varchar, Date,106) AS [Date], Origin, Destination, TCSWeight, isnull(lorry_hire, Total) AS lorry_hire FROM tcs_entry WHERE CAST([Date] as date) BETWEEN @fromDate AND @toDate and Vehicle_no=@vehicleNo and tcs_type='TC' order by Date desc, Origin, Destination";

                    cmd.Parameters.Add(new SqlParameter("@fromDate", query.FromDate ?? string.Empty));
                    cmd.Parameters.Add(new SqlParameter("@toDate", query.ToDate ?? string.Empty));
                    cmd.Parameters.Add(new SqlParameter("@vehicleNo", query.VehicleNo ?? string.Empty));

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

                return new FeedRouteReportResponse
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

    public class CheckFeedRouteTcsHandler : IRequestHandler<CheckFeedRouteTcsQuery, FeedRouteTcsCheckResponse>
    {
        private readonly ERPContext _context;

        public CheckFeedRouteTcsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<FeedRouteTcsCheckResponse> Handle(CheckFeedRouteTcsQuery query, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"select * from mnfheader where refno=@refno
                                       union
                                        select * from  [209.126.119.140].ASCM.dbo.MnfHeader where refno=@refno
                                       union
                                        select * from  [145.239.7.153].AxpressCargo.dbo.MnfHeader where refno=@refno";
                    cmd.Parameters.Add(new SqlParameter("@refno", query.TcsNo ?? string.Empty));

                    using (var rdr = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        var exists = await rdr.ReadAsync(cancellationToken);
                        return new FeedRouteTcsCheckResponse
                        {
                            Exists = exists,
                            Message = exists ? null : "Validation: No Challan in TCS please add Challan First !"
                        };
                    }
                }
            }
            finally
            {
                if (!wasOpen) connection.Close();
            }
        }
    }
}
