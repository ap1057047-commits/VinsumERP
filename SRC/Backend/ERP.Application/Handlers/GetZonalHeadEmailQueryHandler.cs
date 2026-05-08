using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetZonalHeadEmailQueryHandler
    {
        private readonly ERPContext _context;

        public GetZonalHeadEmailQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(GetZonalHeadEmailQuery query)
        {
            try
            {
                string emailId = string.Empty;

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "uspAdminModuleGetData";
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@ACTION", "getZonalHeadEmailID"));
                    command.Parameters.Add(new SqlParameter("@Branch_Code", query.BranchCode));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            emailId = reader[0]?.ToString();
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<string>
                {
                    Success = true,
                    Data = emailId,
                    Message = "Zonal head email retrieved successfully."
                };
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