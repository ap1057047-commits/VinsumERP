using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class SaveBranchRequirementCommandHandler
    {
        private readonly ERPContext _context;

        public SaveBranchRequirementCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(SaveBranchRequirementCommand command)
        {
            try
            {
                // Validations
                if (command.RequirementId <= 0)
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Please select Requirement!"
                    };
                }

                if (command.Quantity <= 0)
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Please enter the Quantity!"
                    };
                }

                if (command.TAT == DateTime.MinValue)
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Please select a valid Date!"
                    };
                }

                if (string.IsNullOrWhiteSpace(command.ReasonOfRequirement))
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Please enter the Reason of Requirement!"
                    };
                }

                if (command.Quotation1 <= 0)
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Please enter Quotation-1 Value!"
                    };
                }

                if (string.IsNullOrWhiteSpace(command.BranchQuotationFile1))
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Please upload Quotation-1 file!"
                    };
                }

                string result = string.Empty;

                using (var cmd = _context.Database.GetDbConnection().CreateCommand())
                {
                    cmd.CommandText = "uspAdminModuleBranchRequirementSaveData";
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@Request_Date", SqlDbType.Date) { Value = command.RequestDate });
                    cmd.Parameters.Add(new SqlParameter("@Branch", SqlDbType.VarChar) { Value = command.Branch.Split('-')[0].Trim() });
                    cmd.Parameters.Add(new SqlParameter("@Zone", SqlDbType.VarChar) { Value = command.Zone });
                    cmd.Parameters.Add(new SqlParameter("@Request_Raised_By", SqlDbType.BigInt) { Value = command.RequestRaisedBy });
                    cmd.Parameters.Add(new SqlParameter("@Requirement", SqlDbType.VarChar) { Value = command.RequirementId });
                    cmd.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Int) { Value = command.Quantity });
                    cmd.Parameters.Add(new SqlParameter("@TAT", SqlDbType.DateTime) { Value = command.TAT });
                    cmd.Parameters.Add(new SqlParameter("@Reason_Of_Requirement", SqlDbType.VarChar) { Value = command.ReasonOfRequirement });

                    var lastServiceParam = new SqlParameter("@Last_Service_And_purchase", SqlDbType.Date);
                    if (command.LastServiceAndPurchase.HasValue)
                    {
                        lastServiceParam.Value = command.LastServiceAndPurchase.Value;
                    }
                    else
                    {
                        lastServiceParam.Value = DBNull.Value;
                    }
                    cmd.Parameters.Add(lastServiceParam);

                    cmd.Parameters.Add(new SqlParameter("@Quotation_1", SqlDbType.Decimal) { Value = command.Quotation1 });
                    cmd.Parameters.Add(new SqlParameter("@Quotation_2", SqlDbType.Decimal) { Value = command.Quotation2 });
                    cmd.Parameters.Add(new SqlParameter("@Quotation_3", SqlDbType.Decimal) { Value = command.Quotation3 });
                    cmd.Parameters.Add(new SqlParameter("@BranchQuotationFile1", SqlDbType.VarChar) { Value = command.BranchQuotationFile1 ?? string.Empty });
                    cmd.Parameters.Add(new SqlParameter("@BranchQuotationFile2", SqlDbType.VarChar) { Value = command.BranchQuotationFile2 ?? string.Empty });
                    cmd.Parameters.Add(new SqlParameter("@BranchQuotationFile3", SqlDbType.VarChar) { Value = command.BranchQuotationFile3 ?? string.Empty });
                    cmd.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.VarChar) { Value = command.Remarks ?? string.Empty });
                    cmd.Parameters.Add(new SqlParameter("@Created_by", SqlDbType.VarChar) { Value = command.UserCode });
                    cmd.Parameters.Add(new SqlParameter("@Created_On", SqlDbType.DateTime) { Value = DateTime.Now.Date });

                    var resultParam = new SqlParameter("@Result", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(resultParam);

                    await _context.Database.OpenConnectionAsync();
                    await cmd.ExecuteNonQueryAsync();
                    await _context.Database.CloseConnectionAsync();

                    result = resultParam.Value?.ToString();
                }

                if (result == "Success")
                {
                    return new ApiResponseDto<string>
                    {
                        Success = true,
                        Message = "Data saved successfully!",
                        Data = result
                    };
                }
                else
                {
                    return new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "Unable to save data!",
                        Data = result
                    };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<string>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}