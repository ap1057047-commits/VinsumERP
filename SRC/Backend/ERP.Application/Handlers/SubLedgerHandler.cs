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
    public class GetSubLedgerListHandler : IRequestHandler<GetSubLedgerListQuery, List<SubLedgerItem>>
    {
        private readonly ERPContext _context;

        public GetSubLedgerListHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<SubLedgerItem>> Handle(GetSubLedgerListQuery query, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var sql = @"SELECT A.SUB_LEDGER_ID, A.SUB_LEDGER_TYPE, A.SUB_LEDGER_TYPE_DESC, A.STATUS,
                                ISNULL(E.UserName, ISNULL(A.update_by, A.ENTRY_BY)) UPDATE_BY, ISNULL(A.update_date, A.ENTRY_DATE) Update_Date
                            FROM FIN_SUBLEDGER_TYPES A LEFT OUTER JOIN EmployeeMaster E ON ISNULL(A.update_by, A.ENTRY_BY)=E.UserCode";

                var dt = new DataTable();
                using (var cmd = connection.CreateCommand())
                using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                {
                    cmd.CommandText = sql;
                    adapter.Fill(dt);
                }

                var list = new List<SubLedgerItem>();
                foreach (DataRow r in dt.Rows)
                {
                    var d = new Dictionary<string, object>();
                    foreach (DataColumn c in dt.Columns)
                        d[c.ColumnName] = r[c] ?? null;

                    list.Add(new SubLedgerItem
                    {
                        SUB_LEDGER_ID = r["SUB_LEDGER_ID"]?.ToString(),
                        SUB_LEDGER_TYPE = r["SUB_LEDGER_TYPE"]?.ToString(),
                        SUB_LEDGER_TYPE_DESC = r["SUB_LEDGER_TYPE_DESC"]?.ToString(),
                        STATUS = r["STATUS"]?.ToString(),
                        UPDATE_BY = r["UPDATE_BY"]?.ToString(),
                        Update_Date = r["Update_Date"]?.ToString()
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

    public class SaveSubLedgerHandler : IRequestHandler<SaveSubLedgerCommand, SubLedgerSaveResponse>
    {
        private readonly ERPContext _context;

        public SaveSubLedgerHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<SubLedgerSaveResponse> Handle(SaveSubLedgerCommand command, CancellationToken cancellationToken)
        {
            var request = command.Request;
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            int inserted = 0, updated = 0;
            var providedUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;

            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    foreach (var it in request.Items)
                    {
                        if (string.IsNullOrWhiteSpace(it.SUB_LEDGER_TYPE) && string.IsNullOrWhiteSpace(it.SUB_LEDGER_ID))
                            continue;

                        if (!string.IsNullOrWhiteSpace(it.SUB_LEDGER_ID))
                        {
                            // Update
                            using (var cmd = connection.CreateCommand())
                            {
                                cmd.Transaction = transaction;
                                cmd.CommandText = @"UPDATE FIN_SUBLEDGER_TYPES SET SUB_LEDGER_TYPE=@type, SUB_LEDGER_TYPE_DESC=@desc, STATUS=@status, update_by=@user, update_date=GETDATE() WHERE SUB_LEDGER_ID=@id";
                                cmd.Parameters.Add(new SqlParameter("@type", it.SUB_LEDGER_TYPE ?? string.Empty));
                                cmd.Parameters.Add(new SqlParameter("@desc", it.SUB_LEDGER_TYPE_DESC ?? string.Empty));
                                cmd.Parameters.Add(new SqlParameter("@status", it.STATUS ?? string.Empty));
                                cmd.Parameters.Add(new SqlParameter("@user", providedUser));
                                cmd.Parameters.Add(new SqlParameter("@id", it.SUB_LEDGER_ID));

                                var rows = await cmd.ExecuteNonQueryAsync(cancellationToken);
                                if (rows > 0) updated++;
                            }
                        }
                        else
                        {
                            // Insert
                            using (var cmd = connection.CreateCommand())
                            {
                                cmd.Transaction = transaction;
                                cmd.CommandText = @"INSERT INTO FIN_SUBLEDGER_TYPES(SUB_LEDGER_TYPE, SUB_LEDGER_TYPE_DESC, STATUS, ENTRY_BY, ENTRY_DATE) VALUES(@type, @desc, @status, @user, GETDATE())";
                                cmd.Parameters.Add(new SqlParameter("@type", it.SUB_LEDGER_TYPE ?? string.Empty));
                                cmd.Parameters.Add(new SqlParameter("@desc", it.SUB_LEDGER_TYPE_DESC ?? string.Empty));
                                cmd.Parameters.Add(new SqlParameter("@status", it.STATUS ?? string.Empty));
                                cmd.Parameters.Add(new SqlParameter("@user", providedUser));

                                var rows = await cmd.ExecuteNonQueryAsync(cancellationToken);
                                if (rows > 0) inserted++;
                            }
                        }
                    }

                    transaction.Commit();

                    if (!wasOpen) connection.Close();

                    return new SubLedgerSaveResponse { Inserted = inserted, Updated = updated };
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
