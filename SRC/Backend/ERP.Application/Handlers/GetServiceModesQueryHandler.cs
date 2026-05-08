using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetServiceModesQueryHandler
    {
        private readonly ERPContext _context;

        public GetServiceModesQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<ServiceModeDto>>> Handle(GetServiceModesQuery query)
        {
            try
            {
                var modes = new List<ServiceModeDto>();

                var sql = "SELECT Code, Code + ' - ' + Product_Name + ' - ' + SAC as ProductName FROM Service_Mode WHERE IsActive = 'Y'";

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            modes.Add(new ServiceModeDto
                            {
                                Code = reader["Code"]?.ToString(),
                                ProductName = reader["ProductName"]?.ToString()
                            });
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<List<ServiceModeDto>>
                {
                    Success = true,
                    Data = modes,
                    Message = "Service modes retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<ServiceModeDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}