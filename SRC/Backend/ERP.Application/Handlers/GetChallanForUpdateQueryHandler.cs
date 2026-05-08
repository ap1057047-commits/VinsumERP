using System;
using System.Data;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetChallanForUpdateQueryHandler : IRequestHandler<GetChallanForUpdateQuery, ChallanUpdateDto?>
{
    private readonly ERPContext _context;

    public GetChallanForUpdateQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<ChallanUpdateDto?> Handle(GetChallanForUpdateQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ChallanNo))
        {
            throw new ArgumentException("Challan number is required", nameof(request.ChallanNo));
        }

        var sql = @"
            SELECT TOP (1)
                ChallanNo = CAST(M.RefNo AS VARCHAR(20)),
                ChallanDate = FORMAT(M.ManifestDate, 'dd-MMM-yyyy'),
                FromBranch = M.FromBrn,
                ToBranch = M.ToBrn,
                ChallanType = CASE 
                    WHEN M.ManifestType = 'RC' THEN 'Route Challan'
                    WHEN M.ManifestType = 'DC' THEN 'Delivery Challan'
                    WHEN M.ManifestType = 'PC' THEN 'Pickup Challan'
                    ELSE M.ManifestType END,
                Mode = ISNULL(M.Mode, ''),
                VehicleNo = ISNULL(M.LorryId, ''),
                Packages = M.ManifestPcs,
                Weight = M.ManifestWeight,
                Status = CASE WHEN M.Ack_Ind = 'Y' THEN 'Delivered' ELSE 'Intransit' END,
                TcsNo = ISNULL(
                    NULLIF(
                        STUFF((
                            SELECT DISTINCT
                                ',' + CAST(TD.TCS_NO AS VARCHAR(20))
                            FROM TCS_DISPATCH_DTL TD WITH (NOLOCK)
                            WHERE TD.REFERENCENO = M.RefNo
                                AND TD.TCS_NO IS NOT NULL
                                AND TD.TCS_NO <> 0
                            FOR XML PATH(''), TYPE
                        ).value('.', 'nvarchar(max)'), 1, 1, ''),
                        ''
                    ),
                    ''
                )
            FROM MnfHeader M WITH (NOLOCK)
            WHERE CAST(M.RefNo AS VARCHAR(20)) = @ChallanNo
                OR (M.MnfNo IS NOT NULL AND CAST(M.MnfNo AS VARCHAR(20)) = @ChallanNo)
                OR CAST(M.MnfHdrId AS VARCHAR(20)) = @ChallanNo
            ORDER BY M.ManifestDate DESC";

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
            command.CommandType = CommandType.Text;

            var challanParam = command.CreateParameter();
            challanParam.ParameterName = "@ChallanNo";
            challanParam.Value = request.ChallanNo.Trim();
            command.Parameters.Add(challanParam);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new ChallanUpdateDto
            {
                ChallanNo = reader["ChallanNo"]?.ToString() ?? string.Empty,
                ChallanDate = reader["ChallanDate"]?.ToString() ?? string.Empty,
                FromBranch = reader["FromBranch"]?.ToString() ?? string.Empty,
                ToBranch = reader["ToBranch"]?.ToString() ?? string.Empty,
                ChallanType = reader["ChallanType"]?.ToString() ?? string.Empty,
                Mode = reader["Mode"]?.ToString() ?? string.Empty,
                VehicleNo = reader["VehicleNo"]?.ToString() ?? string.Empty,
                Packages = reader["Packages"] is DBNull ? null : Convert.ToInt64(reader["Packages"]),
                Weight = reader["Weight"] is DBNull ? null : Convert.ToDecimal(reader["Weight"]),
                Status = reader["Status"]?.ToString() ?? string.Empty,
                TcsNo = reader["TcsNo"]?.ToString() ?? string.Empty
            };
        }
        finally
        {
            if (wasClosed && connection.State == ConnectionState.Open)
            {
                await connection.CloseAsync();
            }
        }
    }
}

