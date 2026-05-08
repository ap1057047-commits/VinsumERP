using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers;

public class GetCcpZonesHandler : IRequestHandler<GetCcpZonesQuery, List<object>>
{
    private readonly ERPContext _context;

    public GetCcpZonesHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<object>> Handle(GetCcpZonesQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var zones = new List<object>();
            string query;

            if (request.BranchType == "CRPRT" || string.IsNullOrEmpty(request.BranchCode))
            {
                query = "SELECT DISTINCT NEW_ZONE VAL FROM BRANCH_MASTER WHERE NEW_ZONE IS NOT NULL AND ISACTIVE='Y' ORDER BY 1";
            }
            else
            {
                query = "SELECT DISTINCT NEW_ZONE VAL FROM BRANCH_MASTER WHERE NEW_ZONE IS NOT NULL AND Branch_code=@branchCode AND ISACTIVE='Y' ORDER BY 1";
            }

            using var command = connection.CreateCommand();
            command.CommandText = query;

            if (request.BranchType != "CRPRT" && !string.IsNullOrEmpty(request.BranchCode))
            {
                command.Parameters.Add(new SqlParameter("@branchCode", request.BranchCode));
            }

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                zones.Add(new { val = reader["VAL"].ToString() });
            }

            return zones;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class GetCcpChallanSummaryHandler : IRequestHandler<GetCcpChallanSummaryQuery, List<Dictionary<string, object>>>
{
    private readonly ERPContext _context;

    public GetCcpChallanSummaryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<Dictionary<string, object>>> Handle(GetCcpChallanSummaryQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var query = @"SELECT TOBRN, SUM(ISNULL(RC,0)) RC, SUM(ISNULL(DC,0)) DC, SUM(ISNULL(LC,0)) LC
                          FROM (SELECT TOBRN, (CASE WHEN ManifestType='RC' THEN COUNT(*) END) RC,
                          (CASE WHEN ManifestType='DC' THEN COUNT(*) END) DC,
                          (CASE WHEN ManifestType='LC' THEN COUNT(*) END) LC
                          FROM MnfHeader mh
                          JOIN Branch_Master BM ON (mh.ToBrn=BM.Branch_Code AND BM.NEW_ZONE=CASE WHEN @zone='' THEN BM.NEW_ZONE ELSE @zone END)
                          WHERE ACK_IND='N' GROUP BY ToBrn, ManifestType) T
                          GROUP BY ToBrn ORDER BY TOBRN";

            var list = new List<Dictionary<string, object>>();

            using var command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.Add(new SqlParameter("@zone", request.Zone ?? ""));

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }
                list.Add(row);
            }

            return list;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class GetCcpManifestHandler : IRequestHandler<GetCcpManifestQuery, List<Dictionary<string, object>>>
{
    private readonly ERPContext _context;

    public GetCcpManifestHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<Dictionary<string, object>>> Handle(GetCcpManifestQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var query = @"SELECT MnfHdrId, FromBrn, ToBrn, ManifestDate, ManifestWeight, ManifestPcs, ManifestType, LorryId
                          FROM MnfHeader
                          WHERE ToBrn=@branch AND ManifestType=@manifestType AND ACK_IND='N'
                          ORDER BY ManifestDate DESC";

            var list = new List<Dictionary<string, object>>();

            using var command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.Add(new SqlParameter("@branch", request.Branch ?? ""));
            command.Parameters.Add(new SqlParameter("@manifestType", request.ManifestType ?? ""));

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }
                list.Add(row);
            }

            return list;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}
