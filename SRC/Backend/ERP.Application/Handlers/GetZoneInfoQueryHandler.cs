using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetZoneInfoQueryHandler
    {
        private readonly ERPContext _context;

        public GetZoneInfoQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(GetZoneInfoQuery query)
        {
            try
            {
                string zoneName = string.Empty;

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "uspAdminModuleGetData";
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@ACTION", "getZoneName"));
                    command.Parameters.Add(new SqlParameter("@Branch_Code", query.BranchCode));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            zoneName = reader["NEW_ZONE"]?.ToString();
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<string>
                {
                    Success = true,
                    Data = zoneName,
                    Message = "Zone information retrieved successfully."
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