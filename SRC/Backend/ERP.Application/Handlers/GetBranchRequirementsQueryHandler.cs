using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetBranchRequirementsQueryHandler
    {
        private readonly ERPContext _context;

        public GetBranchRequirementsQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<BranchRequirementGridDto>>> Handle(GetBranchRequirementsQuery query)
        {
            try
            {
                var requirements = new List<BranchRequirementGridDto>();

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "uspAdminModuleGetData";
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@ACTION", "getBranceRequirementData"));
                    command.Parameters.Add(new SqlParameter("@Branch_Code", query.BranchCode));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            requirements.Add(new BranchRequirementGridDto
                            {
                                Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                                RequestDate = reader["Request_Date"] != DBNull.Value ? Convert.ToDateTime(reader["Request_Date"]) : DateTime.MinValue,
                                Branch = reader["Branch"]?.ToString(),
                                Zone = reader["Zone"]?.ToString(),
                                RequestRaisedBy = reader["Request_Raised_By"]?.ToString(),
                                Requirement = reader["Requirement"]?.ToString(),
                                Quantity = reader["Quantity"] != DBNull.Value ? Convert.ToInt32(reader["Quantity"]) : 0,
                                TAT = reader["TAT"] != DBNull.Value ? Convert.ToDateTime(reader["TAT"]) : DateTime.MinValue,
                                ReasonOfRequirement = reader["Reason_Of_Requirement"]?.ToString(),
                                LastServiceAndPurchase = reader["Last_Service_And_purchase"] != DBNull.Value ? Convert.ToDateTime(reader["Last_Service_And_purchase"]) : null,
                                Quotation1 = reader["Quotation_1"] != DBNull.Value ? Convert.ToDecimal(reader["Quotation_1"]) : 0,
                                Quotation2 = reader["Quotation_2"] != DBNull.Value ? Convert.ToDecimal(reader["Quotation_2"]) : 0,
                                Quotation3 = reader["Quotation_3"] != DBNull.Value ? Convert.ToDecimal(reader["Quotation_3"]) : 0,
                                BranchQuotationFile1 = reader["BranchQuotationFile1"]?.ToString(),
                                BranchQuotationFile2 = reader["BranchQuotationFile2"]?.ToString(),
                                BranchQuotationFile3 = reader["BranchQuotationFile3"]?.ToString(),
                                Remarks = reader["Remarks"]?.ToString(),
                                Status = reader["Status"]?.ToString()
                            });
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<List<BranchRequirementGridDto>>
                {
                    Success = true,
                    Data = requirements,
                    Message = "Branch requirements retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<BranchRequirementGridDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}