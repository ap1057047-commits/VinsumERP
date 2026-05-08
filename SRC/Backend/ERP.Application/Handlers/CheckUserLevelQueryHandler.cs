using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class CheckUserLevelQueryHandler
    {
        private readonly ERPContext _context;

        public CheckUserLevelQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<string>> Handle(CheckUserLevelQuery query)
        {
            try
            {
                string userLevel = string.Empty;

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "uspAdminModuleGetData";
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@ACTION", "checkUserLevel"));
                    command.Parameters.Add(new SqlParameter("@UserID", query.UserId));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userLevel = reader[0]?.ToString();
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<string>
                {
                    Success = true,
                    Data = userLevel,
                    Message = "User level retrieved successfully."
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