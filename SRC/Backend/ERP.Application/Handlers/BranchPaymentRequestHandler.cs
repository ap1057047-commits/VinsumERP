using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class BranchPaymentRequestHandler :
        IRequestHandler<GetBranchPaymentRequestBranchesQuery, List<BranchOptionDto>>,
        IRequestHandler<GetAccountSuggestionsQuery, List<string>>,
        IRequestHandler<GetVendorSuggestionsQuery, List<string>>,
        IRequestHandler<SaveBranchPaymentRequestCommand, BranchPaymentSaveResponse>
    {
        private readonly ERPContext _context;

        public BranchPaymentRequestHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<BranchOptionDto>> Handle(GetBranchPaymentRequestBranchesQuery request, CancellationToken cancellationToken)
        {
            var sql = "SELECT BRANCH_CODE VAL, convert(varchar,BRANCH_CODE)+' > '+ BRANCH_NAME AS TEXT FROM BRANCH_MASTER WHERE ISACTIVE='Y' ORDER BY BRANCH_CODE";
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;

            try
            {
                if (!wasOpen) await conn.OpenAsync(cancellationToken);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    var result = new List<BranchOptionDto>();
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            result.Add(new BranchOptionDto
                            {
                                VAL = reader[0]?.ToString(),
                                TEXT = reader[1]?.ToString()
                            });
                        }
                    }
                    return result;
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

        public async Task<List<string>> Handle(GetAccountSuggestionsQuery request, CancellationToken cancellationToken)
        {
            var sql = "select GL_ACCOUNT_CODE + ' - ' + GL_ACCOUNT_DESC ACCOUNT_DISCRIPTION from FIN_GL_ACCOUNTS WHERE GL_ACCOUNT_DESC LIKE @p";
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;

            try
            {
                if (!wasOpen) await conn.OpenAsync(cancellationToken);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    var param = cmd.CreateParameter();
                    param.ParameterName = "@p";
                    param.Value = "%" + (request.Prefix ?? string.Empty) + "%";
                    cmd.Parameters.Add(param);

                    var result = new List<string>();
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            result.Add(reader[0]?.ToString());
                        }
                    }
                    return result;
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

        public async Task<List<string>> Handle(GetVendorSuggestionsQuery request, CancellationToken cancellationToken)
        {
            var sql = "select distinct VENDOR_NAME from Branch_Payment_Request WHERE VENDOR_NAME LIKE @p";
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;

            try
            {
                if (!wasOpen) await conn.OpenAsync(cancellationToken);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    var param = cmd.CreateParameter();
                    param.ParameterName = "@p";
                    param.Value = "%" + (request.Prefix ?? string.Empty) + "%";
                    cmd.Parameters.Add(param);

                    var result = new List<string>();
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            result.Add(reader[0]?.ToString());
                        }
                    }
                    return result;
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

        public async Task<BranchPaymentSaveResponse> Handle(SaveBranchPaymentRequestCommand request, CancellationToken cancellationToken)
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
                        if (request.Items == null || request.Items.Count == 0)
                            throw new Exception("No rows to save");

                        foreach (var row in request.Items)
                        {
                            // only process rows with selected branch
                            if (string.IsNullOrWhiteSpace(row.Branch)) continue;

                            // validations mirroring legacy checks
                            if (string.IsNullOrWhiteSpace(row.AccountDescription) || !row.AccountDescription.Contains("-"))
                                throw new Exception("Validation: Please Select Description from List Only !");
                            if (string.IsNullOrWhiteSpace(row.FromDate)) throw new Exception("Validation: Please Enter From date!");
                            if (string.IsNullOrWhiteSpace(row.ToDate)) throw new Exception("Validation: Please Enter To date!");
                            if (string.IsNullOrWhiteSpace(row.Narration)) throw new Exception("Validation: Please Enter Narration !");
                            if (string.IsNullOrWhiteSpace(row.VendorName)) throw new Exception("Validation: Please Enter Vendor Name !");
                            if (string.IsNullOrWhiteSpace(row.Amount) || !decimal.TryParse(row.Amount, out var amt) || amt <= 0)
                                throw new Exception("Validation: Please Enter Amount !");

                            var acctCode = row.AccountDescription.Split('-')[0].Trim();

                            var sql = @"INSERT INTO Branch_Payment_Request (BRANCH, ACCOUNT_DESCRIPTION, FROM_DATE, TO_DATE, NARRATION, VENDOR_NAME, AMOUNT, APPROVED_STATUS, CREATED_BY, CREATED_ON, APPROVED_BY, APPROVED_ON)
                                        VALUES(@branch, @acct, @fromDate, @toDate, @narration, @vendor, @amount, 'P', @createdBy, GETDATE(), NULL, NULL)";

                            using (var cmd = new SqlCommand(sql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@branch", row.Branch);
                                cmd.Parameters.AddWithValue("@acct", acctCode);
                                cmd.Parameters.AddWithValue("@fromDate", row.FromDate);
                                cmd.Parameters.AddWithValue("@toDate", row.ToDate);
                                cmd.Parameters.AddWithValue("@narration", row.Narration);
                                cmd.Parameters.AddWithValue("@vendor", row.VendorName);
                                cmd.Parameters.AddWithValue("@amount", amt);
                                cmd.Parameters.AddWithValue("@createdBy", request.CreatedBy ?? "API");
                                await cmd.ExecuteNonQueryAsync(cancellationToken);
                            }
                        }

                        await transaction.CommitAsync(cancellationToken);
                        return new BranchPaymentSaveResponse { success = true };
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
