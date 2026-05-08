using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class GetCofEntryHandler : IRequestHandler<GetCofEntryQuery, CofEntryResponse>
    {
        private readonly ERPContext _context;

        public GetCofEntryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<CofEntryResponse> Handle(GetCofEntryQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var response = new CofEntryResponse();

                // Get header
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT TOP 1 * FROM Cof_Entry WHERE Cof_No = @cof";
                    cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? string.Empty));

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        if (await reader.ReadAsync(cancellationToken))
                        {
                            var header = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                header[reader.GetName(i)] = reader.GetValue(i);
                            }
                            response.Header = header;
                        }
                    }
                }

                // Get lines
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM Cof_lines WHERE Cof_No = @cof";
                    cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? string.Empty));

                    var lines = new List<Dictionary<string, object>>();
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            var line = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                line[reader.GetName(i)] = reader.GetValue(i);
                            }
                            lines.Add(line);
                        }
                    }
                    response.Lines = lines;
                }

                // Get branches
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT Branch_Code, Branch_Code + ' - ' + Branch_Name text FROM Branch_Master WHERE IsActive='Y' ORDER BY Branch_Name";

                    var branches = new List<BranchOption>();
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            branches.Add(new BranchOption
                            {
                                Value = reader["Branch_Code"].ToString(),
                                Label = reader["text"].ToString()
                            });
                        }
                    }
                    response.Branches = branches;
                }

                return response;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }

    public class SaveCofHandler : IRequestHandler<SaveCofCommand, CofSaveResponse>
    {
        private readonly ERPContext _context;

        public SaveCofHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<CofSaveResponse> Handle(SaveCofCommand request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            try
            {
                // Check if exists
                bool exists;
                using (var cmd = connection.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = "SELECT COUNT(1) FROM Cof_Entry WHERE Cof_No = @cof";
                    cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? ""));
                    var count = (int)await cmd.ExecuteScalarAsync(cancellationToken);
                    exists = count > 0;
                }

                // Insert or update header
                using (var cmd = connection.CreateCommand())
                {
                    cmd.Transaction = transaction;

                    if (exists)
                    {
                        cmd.CommandText = @"UPDATE Cof_Entry SET Booking_Branch=@branch, Customer_Code=@custCode, Customer_Name=@custName, 
                                          Dispatched_from=@disFrom, Dispatched_to=@disTo, Tpt_mode=@tpt, No_of_Article=@articles, 
                                          Delivery_status=@delSt, Actual_booking_wt=@booked, Actual_delivery_wt=@delW, Pkg_Mode=@pkg, 
                                          Remarks=@remarks, Total_Inv_Amt=@tot, modify_by=@user WHERE Cof_No=@cof";
                    }
                    else
                    {
                        cmd.CommandText = @"INSERT INTO Cof_Entry (Cof_No, Booking_Branch, Customer_Code, Customer_Name, Dispatched_from, 
                                          Dispatched_to, Tpt_mode, No_of_Article, Delivery_status, Actual_booking_wt, Actual_delivery_wt, 
                                          Pkg_Mode, Remarks, Total_Inv_Amt, status, created_by, Created_on, branch)
                                          VALUES(@cof, @branch, @custCode, @custName, @disFrom, @disTo, @tpt, @articles, @delSt, @booked, 
                                          @delW, @pkg, @remarks, @tot, 'P', @user, GETDATE(), @branch)";
                    }

                    cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@branch", request.BookingBranch ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@custCode", (object?)request.CustomerCode ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@custName", request.CustomerName ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@disFrom", request.DispatchedFrom ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@disTo", request.DispatchedTo ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@tpt", request.TptMode ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@articles", (object?)request.NoOfArticle ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@delSt", request.DeliveryStatus ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@booked", (object?)request.ActualBookedWeight ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@delW", (object?)request.DeliveredWeight ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@pkg", request.PkgMode ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@remarks", request.Remarks ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@tot", (object?)request.TotalInvAmt ?? DBNull.Value));
                    cmd.Parameters.Add(new SqlParameter("@user", request.UserId ?? "SYSTEM"));

                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                // Delete existing lines
                using (var cmd = connection.CreateCommand())
                {
                    cmd.Transaction = transaction;
                    cmd.CommandText = "DELETE FROM Cof_lines WHERE Cof_No = @cof";
                    cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? ""));
                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                // Insert new lines
                if (request.Lines != null)
                {
                    foreach (var ln in request.Lines)
                    {
                        using (var cmd = connection.CreateCommand())
                        {
                            cmd.Transaction = transaction;
                            cmd.CommandText = @"INSERT INTO Cof_lines (Cof_No, Docket_No, Invoice_No, Docket_Date, Invoice_Date, 
                                              Booking_Weight, Delivery_Weight, Consignor, Consignee, branch, created_by, created_on, status)
                                              VALUES (@cof, @dwb, @inv, @dwbDate, @invDate, @bkwt, @dywt, @conr, @conee, @branch, @user, GETDATE(), 'P')";

                            cmd.Parameters.Add(new SqlParameter("@cof", request.CofNo ?? ""));
                            cmd.Parameters.Add(new SqlParameter("@dwb", ln.Docket_No ?? ""));
                            cmd.Parameters.Add(new SqlParameter("@inv", ln.Invoice_No ?? ""));
                            cmd.Parameters.Add(new SqlParameter("@dwbDate", ln.Docket_Date ?? ""));
                            cmd.Parameters.Add(new SqlParameter("@invDate", ln.Invoice_Date ?? ""));
                            cmd.Parameters.Add(new SqlParameter("@bkwt", ln.Booking_Weight ?? ""));
                            cmd.Parameters.Add(new SqlParameter("@dywt", ln.Delivery_Weight ?? ""));
                            cmd.Parameters.Add(new SqlParameter("@conr", ln.Consignor ?? ""));
                            cmd.Parameters.Add(new SqlParameter("@conee", ln.Consignee ?? ""));
                            cmd.Parameters.Add(new SqlParameter("@branch", request.BookingBranch ?? ""));
                            cmd.Parameters.Add(new SqlParameter("@user", request.UserId ?? "SYSTEM"));

                            await cmd.ExecuteNonQueryAsync(cancellationToken);
                        }
                    }
                }

                await transaction.CommitAsync(cancellationToken);

                return new CofSaveResponse { Saved = true };
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }
}
