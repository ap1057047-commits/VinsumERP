using System;
using System.Data;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class SearchChallanUpdateVehiclesQueryHandler : IRequestHandler<SearchChallanUpdateVehiclesQuery, List<ChallanVehicleDto>>
{
    private readonly ERPContext _context;

    public SearchChallanUpdateVehiclesQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<ChallanVehicleDto>> Handle(SearchChallanUpdateVehiclesQuery request, CancellationToken cancellationToken)
    {
        var vehicles = new List<ChallanVehicleDto>();

        if (string.IsNullOrWhiteSpace(request.SearchTerm) || request.SearchTerm.Trim().Length < 2)
        {
            return vehicles;
        }

        const string sql = @"
            SELECT DISTINCT TOP (30)
                VehicleNo = LTRIM(RTRIM(TE.VehicleNo))
            FROM TCS_ENTRY TE WITH (NOLOCK)
            WHERE UPPER(TE.VehicleNo) LIKE '%' + @Search + '%'
            ORDER BY VehicleNo;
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

            var searchParam = command.CreateParameter();
            searchParam.ParameterName = "@Search";
            searchParam.Value = request.SearchTerm.Trim().ToUpperInvariant();
            command.Parameters.Add(searchParam);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var vehicleNo = reader["VehicleNo"]?.ToString();
                if (string.IsNullOrWhiteSpace(vehicleNo))
                {
                    continue;
                }

                vehicles.Add(new ChallanVehicleDto { VehicleNo = vehicleNo });
            }
        }
        finally
        {
            if (wasClosed && connection.State == ConnectionState.Open)
            {
                await connection.CloseAsync();
            }
        }

        return vehicles;
    }
}

