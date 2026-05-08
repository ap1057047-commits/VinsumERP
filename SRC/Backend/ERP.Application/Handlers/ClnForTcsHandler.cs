using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class ClnForTcsHandler : IRequestHandler<SubmitClnForTcsCommand, ClnForTcsSubmitResponse>
    {
        private readonly ERPContext _context;

        public ClnForTcsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ClnForTcsSubmitResponse> Handle(SubmitClnForTcsCommand request, CancellationToken cancellationToken)
        {
            var conn = (SqlConnection)_context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;

            try
            {
                if (!wasOpen) await conn.OpenAsync(cancellationToken);

                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        var challanList = request.ChallanNumbers.Split(',')
                            .Select(c => c.Trim())
                            .Where(c => !string.IsNullOrEmpty(c))
                            .ToList();

                        foreach (var challan in challanList)
                        {
                            string sql;
                            if (request.Type == "TCS")
                            {
                                sql = @"INSERT INTO CLN_FOR_TCS
                                        SELECT @challan, 'N', GETDATE(), NULL, @createdBy
                                        WHERE NOT EXISTS (SELECT 'X' FROM CLN_FOR_TCS WHERE MNFHDRID=@challan)";
                            }
                            else // DRS
                            {
                                sql = @"INSERT INTO CLN_FOR_DRS
                                        SELECT @challan, GETDATE(), @createdBy
                                        WHERE NOT EXISTS (SELECT 'X' FROM CLN_FOR_DRS WHERE MNFHDRID=@challan)";
                            }

                            using (var cmd = new SqlCommand(sql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@challan", challan);
                                cmd.Parameters.AddWithValue("@createdBy", request.CreatedBy ?? string.Empty);
                                await cmd.ExecuteNonQueryAsync(cancellationToken);
                            }
                        }

                        await transaction.CommitAsync(cancellationToken);
                        return new ClnForTcsSubmitResponse { success = true, message = "Saved Successfully !!!" };
                    }
                    catch
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        throw;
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
        }
    }
}
