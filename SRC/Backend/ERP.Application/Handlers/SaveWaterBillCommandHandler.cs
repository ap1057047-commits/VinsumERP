using ERP.Application.Commands;
using ERP.Application.DTOs;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers;

public class SaveWaterBillCommandHandler : IRequestHandler<SaveWaterBillCommand, CommandResult>
{
    private readonly ERPContext _context;
    private readonly IConfiguration _configuration;
    private readonly CommandExecutor _commandExecutor;

    public SaveWaterBillCommandHandler(ERPContext context, IConfiguration configuration, CommandExecutor queryExecutor)
    {
        _context = context;
        _configuration = configuration;
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        _commandExecutor = new CommandExecutor(connectionString!);
    }

    public async Task<CommandResult> Handle(SaveWaterBillCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var parameters = new[]
            {
                    new SqlParameter("@Branch", SqlDbType.VarChar) { Value = request.Branch },
                    new SqlParameter("@Zone", SqlDbType.VarChar) { Value = request.Zone },
                    new SqlParameter("@Property_Type", SqlDbType.VarChar) { Value = request.PropertyType },
                    new SqlParameter("@Bill_No", SqlDbType.VarChar) { Value = request.BillNo ?? (object)DBNull.Value },
                    new SqlParameter("@Vendor_Name", SqlDbType.VarChar) { Value = request.VendorName },
                    new SqlParameter("@Bill_Date", SqlDbType.Date) { Value = request.BillDate },
                    new SqlParameter("@Billing_Month", SqlDbType.Date) { Value = request.BillingMonth },
                    new SqlParameter("@Receiving_Date", SqlDbType.Date) { Value = request.ReceivingDate },
                    new SqlParameter("@Description", SqlDbType.VarChar) { Value = request.Description },
                    new SqlParameter("@Staff_Qty", SqlDbType.Int) { Value = request.StaffQty },
                    new SqlParameter("@Labour_Qty", SqlDbType.Int) { Value = request.LabourQty },
                    new SqlParameter("@All_Qty", SqlDbType.Int) { Value = request.AllQty },
                    new SqlParameter("@Avrg_Ltr", SqlDbType.Decimal) { Value = request.AvrgLtr },
                    new SqlParameter("@Avrg_Ltr_Per_Month", SqlDbType.Decimal) { Value = request.AvrgLtrPerMonth },
                    new SqlParameter("@Item_Name", SqlDbType.VarChar) { Value = request.ItemName },
                    new SqlParameter("@Item_Size", SqlDbType.Int) { Value = request.ItemSize },
                    new SqlParameter("@Used_Qty", SqlDbType.Decimal) { Value = request.UsedQty },
                    new SqlParameter("@Total_Used_Ltr", SqlDbType.Decimal) { Value = request.TotalUsedLtr },
                    new SqlParameter("@Rate", SqlDbType.Decimal) { Value = request.Rate },
                    new SqlParameter("@LastMonthAmnt", SqlDbType.Decimal) { Value = request.LastMonthAmnt },
                    new SqlParameter("@Amount", SqlDbType.Decimal) { Value = request.Amount },
                    new SqlParameter("@Per_litre_Cost", SqlDbType.Decimal) { Value = request.PerLitreCost },
                    new SqlParameter("@Extra_Water_Used", SqlDbType.BigInt) { Value = request.ExtraWaterUsed },
                    new SqlParameter("@Check_Date", SqlDbType.Date) { Value = request.CheckDate },
                    new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = request.Remarks ?? (object)DBNull.Value },
                    new SqlParameter("@Submission_In_Account", SqlDbType.Date) { Value = request.SubmissionInAccount ?? (object)DBNull.Value },
                    new SqlParameter("@UTR_Details", SqlDbType.VarChar) { Value = request.UTRDetails ?? (object)DBNull.Value },
                    new SqlParameter("@Payment_Date", SqlDbType.Date) { Value = request.PaymentDate ?? (object)DBNull.Value },
                    new SqlParameter("@Created_by", SqlDbType.VarChar) { Value = request.CreatedBy },
                    new SqlParameter("@Created_On", SqlDbType.DateTime) { Value = DateTime.Now.Date },
                    new SqlParameter("@Result", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output }
                };

            await _commandExecutor.ExecuteNonQueryAsync("uspAdminModuleWaterBillSaveData", parameters, cancellationToken);

            var result = parameters.Last().Value?.ToString();

            return new CommandResult
            {
                IsSuccess = result == "Success",
                Message = result
            };
        }
        catch (Exception ex)
        {
            return new CommandResult
            {
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }
}

