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
    public class GetMarutiBillsHandler : IRequestHandler<GetMarutiBillsQuery, List<MarutiBillOption>>
    {
        private readonly ERPContext _context;

        public GetMarutiBillsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<MarutiBillOption>> Handle(GetMarutiBillsQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var list = new List<MarutiBillOption>();
                var sql = "select GroupInvNumber as VAL from BillHeader where customername like '%maruti%'";

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            var v = reader["VAL"]?.ToString();
                            list.Add(new MarutiBillOption { Label = v, Value = v });
                        }
                    }
                }

                return list;
            }
            finally
            {
                if (!wasOpen) connection.Close();
            }
        }
    }

    public class SubmitMarutiBillHandler : IRequestHandler<SubmitMarutiBillCommand, MarutiBillSubmitResponse>
    {
        private readonly ERPContext _context;

        public SubmitMarutiBillHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<MarutiBillSubmitResponse> Handle(SubmitMarutiBillCommand command, CancellationToken cancellationToken)
        {
            var req = command.Request;
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    var modifiedBy = string.IsNullOrEmpty(req.ModifiedBy) ? "WEB" : req.ModifiedBy;

                    // Insert history
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "insert into BillHeader_History select * from BillHeader where GroupInvNumber=@groupInv";
                        cmd.Parameters.Add(new SqlParameter("@groupInv", req.BillNo));
                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }

                    // Update BillHeader
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "update BillHeader set Cust_Inv_No=@invNo, modifiedby=@modifiedBy, modifiedon=getdate() where GroupInvNumber=@groupInv";
                        cmd.Parameters.Add(new SqlParameter("@invNo", req.InvNo ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@modifiedBy", modifiedBy));
                        cmd.Parameters.Add(new SqlParameter("@groupInv", req.BillNo));
                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }

                    transaction.Commit();

                    if (!wasOpen) connection.Close();

                    return new MarutiBillSubmitResponse
                    {
                        Success = true,
                        Message = "Data Submitted successfully!"
                    };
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
