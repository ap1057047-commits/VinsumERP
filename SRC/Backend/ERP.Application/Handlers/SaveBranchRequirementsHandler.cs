using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class SaveBranchRequirementsHandler : IRequestHandler<SaveBranchRequirementsCommand, string>
    {
        private readonly ERPContext _context;

        public SaveBranchRequirementsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<string> Handle(SaveBranchRequirementsCommand request, CancellationToken cancellationToken)
        {
            var result = new SqlParameter("@Result", SqlDbType.VarChar, 100)
            {
                Direction = ParameterDirection.Output
            };

            await _context.Database.ExecuteSqlRawAsync(
                @"EXEC uspAdminModuleBranchRequirementMasterSaveData
                @Requirement_Type = {0},
                @Requirement_Name = {1},
                @CreatedBy = {2},
                @Result = @Result OUTPUT",
                request.RequirementType,
                request.RequirementName,
                request.CreatedBy,
                result
            );

            return result.Value?.ToString() ?? "Failed";
        }
    }
}
