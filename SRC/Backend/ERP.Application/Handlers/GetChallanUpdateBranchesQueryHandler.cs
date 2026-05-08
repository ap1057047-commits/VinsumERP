using System;
using System.Data;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetChallanUpdateBranchesQueryHandler : IRequestHandler<GetChallanUpdateBranchesQuery, List<ChallanBranchDto>>
{
    private readonly ERPContext _context;

    public GetChallanUpdateBranchesQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<ChallanBranchDto>> Handle(GetChallanUpdateBranchesQuery request, CancellationToken cancellationToken)
    {
        var branches = new List<ChallanBranchDto>();

        const string sql = @"
            SELECT TOP (150)
                BranchCode = BM.Branch_Code,
                BranchName = ISNULL(NULLIF(LTRIM(RTRIM(BM.Branch_Name)), ''), BM.Branch_Code)
            FROM Branch_Master BM WITH (NOLOCK)
            WHERE (BM.IsActive IS NULL OR BM.IsActive = 'Y')
              AND (@FromBranch IS NULL OR BM.Branch_Code <> @FromBranch)
            ORDER BY BM.Branch_Name, BM.Branch_Code;
        ";

        var connection = _context.Database.GetDbConnection();
        var wasClosed = connection.State == ConnectionState.Closed;

        if (wasClosed)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = sql;

            var fromBranchParam = command.CreateParameter();
            fromBranchParam.ParameterName = "@FromBranch";
            fromBranchParam.Value = string.IsNullOrWhiteSpace(request.FromBranch) ? DBNull.Value : request.FromBranch.Trim().ToUpperInvariant();
            command.Parameters.Add(fromBranchParam);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                branches.Add(new ChallanBranchDto
                {
                    BranchCode = reader["BranchCode"]?.ToString() ?? string.Empty,
                    BranchName = reader["BranchName"]?.ToString() ?? string.Empty
                });
            }
        }
        finally
        {
            if (wasClosed && connection.State == ConnectionState.Open)
            {
                await connection.CloseAsync();
            }
        }

        return branches;
    }
}

