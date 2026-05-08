using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetRequirementMasterQueryHandler
    {
        private readonly ERPContext _context;

        public GetRequirementMasterQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<RequirementMasterDto>>> Handle(GetRequirementMasterQuery query)
        {
            try
            {
                var requirements = new List<RequirementMasterDto>();

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "uspAdminModuleGetData";
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@ACTION", "getReuirementMasterData"));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            requirements.Add(new RequirementMasterDto
                            {
                                RequirementId = Convert.ToInt32(reader["Requirement_ID"]),
                                Requirement = reader["Requirement"]?.ToString()
                            });
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<List<RequirementMasterDto>>
                {
                    Success = true,
                    Data = requirements,
                    Message = "Requirements retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<RequirementMasterDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}