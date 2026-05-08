using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetActiveBranchesQueryHandler
    {
        private readonly ERPContext _context;

        public GetActiveBranchesQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<BranchDto>>> Handle(GetActiveBranchesQuery query)
        {
            try
            {
                var branches = new List<BranchDto>();

                var sql = @"
                    SELECT 
                        Branch_Code, 
                        Branch_Code + ' - ' + Branch_Name AS Branch 
                    FROM branch_master 
                    WHERE IsActive = 'Y' 
                    ORDER BY Branch_Code";

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            branches.Add(new BranchDto
                            {
                                BranchCode = reader["Branch_Code"]?.ToString(),
                                BranchName = reader["Branch"]?.ToString()
                            });
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<List<BranchDto>>
                {
                    Success = true,
                    Data = branches,
                    Message = "Active branches retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<BranchDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}