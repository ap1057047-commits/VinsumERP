using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ERP.Application.Handlers
{
    public class GetDiscussionPointsListHandler : IRequestHandler<GetDiscussionPointsListQuery, List<DiscussionPointItem>>
    {
        private readonly ERPContext _context;

        public GetDiscussionPointsListHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<DiscussionPointItem>> Handle(GetDiscussionPointsListQuery query, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var sql = "SELECT Id, CONVERT(varchar,Updated_on,106) AS Date, Department, Sub_Department AS Sub_Dpt, Point_of_Discussion, Reference_Documents, UOM, Target, Actual, Remarks, Dept_code FROM DiscussionPoints WHERE Status='Y'";
                if (!string.IsNullOrEmpty(query.Dept)) sql += " AND Dept_code=@dept";

                var dt = new DataTable();
                using (var cmd = connection.CreateCommand())
                using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                {
                    cmd.CommandText = sql;
                    if (!string.IsNullOrEmpty(query.Dept))
                        cmd.Parameters.Add(new SqlParameter("@dept", query.Dept));

                    adapter.Fill(dt);
                }

                var list = new List<DiscussionPointItem>();
                foreach (DataRow r in dt.Rows)
                {
                    list.Add(new DiscussionPointItem
                    {
                        Id = r["Id"]?.ToString(),
                        Date = r["Date"]?.ToString(),
                        Department = r["Department"]?.ToString(),
                        Sub_Dpt = r["Sub_Dpt"]?.ToString(),
                        Point_of_Discussion = r["Point_of_Discussion"]?.ToString(),
                        Reference_Documents = r["Reference_Documents"]?.ToString(),
                        UOM = r["UOM"]?.ToString(),
                        Target = r["Target"]?.ToString(),
                        Actual = r["Actual"]?.ToString(),
                        Remarks = r["Remarks"]?.ToString(),
                        Dept_code = r["Dept_code"]?.ToString()
                    });
                }

                return list;
            }
            finally
            {
                if (!wasOpen) connection.Close();
            }
        }
    }

    public class UpdateDiscussionPointsHandler : IRequestHandler<UpdateDiscussionPointsCommand, DiscussionPointUpdateResponse>
    {
        private readonly ERPContext _context;

        public UpdateDiscussionPointsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<DiscussionPointUpdateResponse> Handle(UpdateDiscussionPointsCommand command, CancellationToken cancellationToken)
        {
            var items = command.Items;
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    // Archive current rows into history
                    var idsCsv = string.Join(",", items.ConvertAll(i => i.id));
                    var insertHistory = $"INSERT INTO DiscussionPoints_History SELECT * FROM DiscussionPoints WHERE Id IN ({idsCsv})";

                    using (var cmdIns = connection.CreateCommand())
                    {
                        cmdIns.Transaction = transaction;
                        cmdIns.CommandText = insertHistory;
                        await cmdIns.ExecuteNonQueryAsync(cancellationToken);
                    }

                    // Update each row
                    var updateSql = "UPDATE DiscussionPoints SET Updated_on=GETDATE(), Updated_by=@updated_by, Target=@target, Actual=@actual, Remarks=@remarks WHERE Id=@id";
                    foreach (var it in items)
                    {
                        using (var cmd = connection.CreateCommand())
                        {
                            cmd.Transaction = transaction;
                            cmd.CommandText = updateSql;
                            cmd.Parameters.Add(new SqlParameter("@updated_by", it.updated_by ?? string.Empty));
                            cmd.Parameters.Add(new SqlParameter("@target", it.target ?? string.Empty));
                            cmd.Parameters.Add(new SqlParameter("@actual", it.actual ?? string.Empty));
                            cmd.Parameters.Add(new SqlParameter("@remarks", it.remarks ?? string.Empty));
                            cmd.Parameters.Add(new SqlParameter("@id", it.id ?? string.Empty));
                            await cmd.ExecuteNonQueryAsync(cancellationToken);
                        }
                    }

                    transaction.Commit();

                    if (!wasOpen) connection.Close();

                    return new DiscussionPointUpdateResponse { Success = true };
                }
                catch
                {
                    transaction.Rollback();
                    if (!wasOpen) connection.Close();
                    throw;
                }
            }
        }
    }
}
