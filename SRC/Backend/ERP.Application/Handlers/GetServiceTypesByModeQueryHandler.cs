using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetServiceTypesByModeQueryHandler
    {
        private readonly ERPContext _context;

        public GetServiceTypesByModeQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<ServiceTypeDto>>> Handle(GetServiceTypesByModeQuery query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query.Mode))
                {
                    return new ApiResponseDto<List<ServiceTypeDto>>
                    {
                        Success = false,
                        Message = "Validation: Mode is required!"
                    };
                }

                var serviceTypes = new List<ServiceTypeDto>();

                var sql = "SELECT ServiceType FROM ExpressProductDetails WHERE Product = @Mode";

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.Add(new SqlParameter("@Mode", query.Mode));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            serviceTypes.Add(new ServiceTypeDto
                            {
                                ServiceType = reader["ServiceType"]?.ToString()
                            });
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<List<ServiceTypeDto>>
                {
                    Success = true,
                    Data = serviceTypes,
                    Message = "Service types retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<ServiceTypeDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}