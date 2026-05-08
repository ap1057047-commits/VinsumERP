using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetBranchInfoQueryHandler
    {
        private readonly ERPContext _context;

        public GetBranchInfoQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<BranchInfoDto>> Handle(GetBranchInfoQuery query)
        {
            try
            {
                BranchInfoDto branchInfo = null;

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "uspAdminModuleGetData";
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@ACTION", "getBranceCodeNameByUser"));
                    command.Parameters.Add(new SqlParameter("@Branch_Code", query.BranchCode));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            branchInfo = new BranchInfoDto
                            {
                                BranchName = reader["branch"]?.ToString()
                            };
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                if (branchInfo == null)
                {
                    return new ApiResponseDto<BranchInfoDto>
                    {
                        Success = false,
                        Message = "Branch information not found."
                    };
                }

                return new ApiResponseDto<BranchInfoDto>
                {
                    Success = true,
                    Data = branchInfo,
                    Message = "Branch information retrieved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<BranchInfoDto>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}