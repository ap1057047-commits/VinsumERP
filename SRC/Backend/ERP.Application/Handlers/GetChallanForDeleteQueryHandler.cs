using System.Data;
using System.Data.Common;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetChallanForDeleteQueryHandler : IRequestHandler<GetChallanForDeleteQuery, ChallanDeleteDto?>
{
    private readonly ERPContext _context;

    public GetChallanForDeleteQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<ChallanDeleteDto?> Handle(GetChallanForDeleteQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ChallanNo))
        {
            throw new ArgumentException("Challan number is required", nameof(request.ChallanNo));
        }

        var connection = _context.Database.GetDbConnection();
        var wasClosed = connection.State == ConnectionState.Closed;

        if (wasClosed)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            var header = await LoadHeaderAsync(connection, request.ChallanNo, cancellationToken);
            if (header == null)
            {
                return null;
            }

            header.Dockets = await LoadDocketsAsync(connection, request.ChallanNo, cancellationToken);
            return header;
        }
        finally
        {
            if (wasClosed && connection.State == ConnectionState.Open)
            {
                await connection.CloseAsync();
            }
        }
    }

    private static async Task<ChallanDeleteDto?> LoadHeaderAsync(DbConnection connection, string challanNo, CancellationToken cancellationToken)
    {
        const string headerSql = @"
            SELECT TOP (1)
                ChallanNo = CAST(M.RefNo AS VARCHAR(20)),
                ChallanDate = FORMAT(M.ManifestDate, 'dd-MMM-yyyy'),
                ChallanType = CASE 
                    WHEN M.ManifestType = 'RC' THEN 'Route Challan'
                    WHEN M.ManifestType = 'DC' THEN 'Delivery Challan'
                    WHEN M.ManifestType = 'PC' THEN 'Pickup Challan'
                    ELSE M.ManifestType END,
                Mode = ISNULL(M.Mode, ''),
                FromBranch = M.FromBrn,
                ToBranch = M.ToBrn,
                Weight = M.ManifestWeight,
                Packages = M.ManifestPcs,
                Status = CASE WHEN M.Ack_Ind = 'Y' THEN 'Delivered' ELSE 'Intransit' END,
                VehicleNo = ISNULL(M.LorryId, ''),
                TcsNo = ISNULL(
                    NULLIF(
                        STUFF((
                            SELECT DISTINCT ',' + CAST(TD.TCS_NO AS VARCHAR(20))
                            FROM TCS_DISPATCH_DTL TD WITH (NOLOCK)
                            WHERE TD.REFERENCENO = M.RefNo
                                AND TD.TCS_NO IS NOT NULL
                                AND TD.TCS_NO <> 0
                            FOR XML PATH(''), TYPE
                        ).value('.', 'nvarchar(max)'), 1, 1, ''),
                        ''
                    ),
                    ''
                ),
                TcsWeight = NULLIF(M.ManifestWeight, 0)
            FROM MnfHeader M WITH (NOLOCK)
            WHERE CAST(M.RefNo AS VARCHAR(20)) = @ChallanNo
               OR (M.MnfNo IS NOT NULL AND CAST(M.MnfNo AS VARCHAR(20)) = @ChallanNo)
               OR CAST(M.MnfHdrId AS VARCHAR(20)) = @ChallanNo
            ORDER BY M.ManifestDate DESC";

        await using var command = connection.CreateCommand();
        command.CommandText = headerSql;
        command.CommandType = CommandType.Text;

        var challanParam = command.CreateParameter();
        challanParam.ParameterName = "@ChallanNo";
        challanParam.Value = challanNo.Trim();
        command.Parameters.Add(challanParam);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new ChallanDeleteDto
        {
            ChallanNo = reader["ChallanNo"]?.ToString() ?? string.Empty,
            ChallanDate = reader["ChallanDate"]?.ToString() ?? string.Empty,
            ChallanType = reader["ChallanType"]?.ToString() ?? string.Empty,
            Mode = reader["Mode"]?.ToString() ?? string.Empty,
            FromBranch = reader["FromBranch"]?.ToString() ?? string.Empty,
            ToBranch = reader["ToBranch"]?.ToString() ?? string.Empty,
            Weight = reader["Weight"] is DBNull ? null : Convert.ToDecimal(reader["Weight"]),
            Packages = reader["Packages"] is DBNull ? null : Convert.ToInt64(reader["Packages"]),
            Status = reader["Status"]?.ToString() ?? string.Empty,
            VehicleNo = reader["VehicleNo"]?.ToString() ?? string.Empty,
            TcsNo = reader["TcsNo"]?.ToString() ?? string.Empty,
            TcsWeight = reader["TcsWeight"] is DBNull ? null : Convert.ToDecimal(reader["TcsWeight"])
        };
    }

    private static async Task<List<ChallanDeleteDocketDto>> LoadDocketsAsync(DbConnection connection, string challanNo, CancellationToken cancellationToken)
    {
        const string detailSql = @"
            SELECT
                DocketNo = CAST(D.Dwbno AS VARCHAR(30)),
                Destination = ISNULL(D.ToBrn, ''),
                Packages = D.Pcs,
                Weight = D.Weight
            FROM MnfHeader M WITH (NOLOCK)
            JOIN Tblmnfdetail D WITH (NOLOCK) ON M.MnfHdrId = D.MnfHdrId
            WHERE CAST(M.RefNo AS VARCHAR(20)) = @ChallanNo
               OR (M.MnfNo IS NOT NULL AND CAST(M.MnfNo AS VARCHAR(20)) = @ChallanNo)
               OR CAST(M.MnfHdrId AS VARCHAR(20)) = @ChallanNo
            ORDER BY D.Dwbno";

        var dockets = new List<ChallanDeleteDocketDto>();

        await using var command = connection.CreateCommand();
        command.CommandText = detailSql;

        var challanParam = command.CreateParameter();
        challanParam.ParameterName = "@ChallanNo";
        challanParam.Value = challanNo.Trim();
        command.Parameters.Add(challanParam);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            dockets.Add(new ChallanDeleteDocketDto
            {
                DocketNo = reader["DocketNo"]?.ToString() ?? string.Empty,
                Destination = reader["Destination"]?.ToString() ?? string.Empty,
                Packages = reader["Packages"] is DBNull ? null : Convert.ToInt64(reader["Packages"]),
                Weight = reader["Weight"] is DBNull ? null : Convert.ToDecimal(reader["Weight"])
            });
        }

        return dockets;
    }
}

