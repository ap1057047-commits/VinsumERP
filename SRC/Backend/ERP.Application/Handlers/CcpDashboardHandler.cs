using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text.RegularExpressions;

namespace ERP.Application.Handlers;

public class GetCcpDashboardMenuHandler : IRequestHandler<GetCcpDashboardMenuQuery, List<object>>
{
    private readonly ERPContext _context;

    public GetCcpDashboardMenuHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<object>> Handle(GetCcpDashboardMenuQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var menu = new List<object>();
            var query = "SELECT DISTINCT Menu_id, MENU_DESC FROM ct_ccp_report";

            using var command = connection.CreateCommand();
            command.CommandText = query;

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                menu.Add(new
                {
                    MenuId = reader["Menu_id"].ToString(),
                    MenuDesc = reader["MENU_DESC"].ToString()
                });
            }

            return menu;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class GetCcpDashboardBranchesHandler : IRequestHandler<GetCcpDashboardBranchesQuery, List<object>>
{
    private readonly ERPContext _context;

    public GetCcpDashboardBranchesHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<object>> Handle(GetCcpDashboardBranchesQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var branches = new List<object>();
            var query = "SELECT Branch_Code, Branch_Name FROM Branch_Master WHERE Branch_Code IN(SELECT DISTINCT PLNTCODE FROM CT_PARTS_MASTER)";

            using var command = connection.CreateCommand();
            command.CommandText = query;

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                branches.Add(new
                {
                    BranchCode = reader["Branch_Code"].ToString(),
                    BranchName = reader["Branch_Name"].ToString()
                });
            }

            return branches;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class GetCcpMonthlyReportHandler : IRequestHandler<GetCcpMonthlyReportQuery, List<object>>
{
    private readonly ERPContext _context;

    public GetCcpMonthlyReportHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<object>> Handle(GetCcpMonthlyReportQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var result = new List<object>();
            var reportData = new List<(string SubMenuId, string SubMenuDesc, string MonthlyQuery)>();

            // First, read all sub-menu reports
            var query = "SELECT sub_menu_id, SUB_MENU_DESC, MONTHLY FROM ct_ccp_report ORDER BY Menu_id, sub_menu_id";
            using var cmd = connection.CreateCommand();
            cmd.CommandText = query;

            using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    var subMenuId = reader["sub_menu_id"].ToString();
                    var subMenuDesc = reader["SUB_MENU_DESC"].ToString();
                    var monthlyQuery = reader["MONTHLY"]?.ToString() ?? string.Empty;
                    reportData.Add((subMenuId, subMenuDesc, monthlyQuery));
                }
            }

            // Now execute count queries for each sub-menu
            foreach (var item in reportData)
            {
                var cleanDesc = RemoveContentInsideBrackets(item.SubMenuDesc);
                int count = 0;

                if (!string.IsNullOrEmpty(item.MonthlyQuery))
                {
                    try
                    {
                        var monthYear = $"{request.Month}-{request.Year}";
                        string modifiedQuery;

                        if (item.MonthlyQuery.Contains("DWBNO"))
                        {
                            modifiedQuery = $"{item.MonthlyQuery} '{monthYear}' AND D.DESTINATION = '{request.Branch}' ";
                        }
                        else
                        {
                            modifiedQuery = $"{item.MonthlyQuery} '{monthYear}' AND EXISTS (SELECT 'X' FROM BillDetail BD WHERE B.GroupInvNumber=BD.GROUPINVNUMBER AND BD.DESTINATION='{request.Branch}')";
                        }

                        using var countCmd = connection.CreateCommand();
                        countCmd.CommandText = modifiedQuery;

                        using var countReader = await countCmd.ExecuteReaderAsync(cancellationToken);
                        while (await countReader.ReadAsync(cancellationToken))
                        {
                            count++;
                        }
                    }
                    catch (Exception)
                    {
                        // If query fails, count remains 0
                        count = 0;
                    }
                }

                result.Add(new
                {
                    SubMenuId = item.SubMenuId,
                    Description = cleanDesc,
                    Monthly = count
                });
            }

            return result;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }

    private string RemoveContentInsideBrackets(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return Regex.Replace(input, "\\([^)]*\\)", string.Empty).Trim();
    }
}

public class GetCcpDayReportHandler : IRequestHandler<GetCcpDayReportQuery, List<object>>
{
    private readonly ERPContext _context;

    public GetCcpDayReportHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<object>> Handle(GetCcpDayReportQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var result = new List<object>();
            var reportData = new List<(string SubMenuId, string SubMenuDesc, string Column1, string Column2, string Column3, string Column4)>();

            // First, read all sub-menu reports
            var query = "SELECT sub_menu_id, SUB_MENU_DESC, COLUMN_1, COLUMN_2, COLUMN_3, COLUMN_4 FROM ct_ccp_report ORDER BY Menu_id, sub_menu_id";
            using var cmd = connection.CreateCommand();
            cmd.CommandText = query;

            using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    var subMenuId = reader["sub_menu_id"].ToString();
                    var subMenuDesc = reader["SUB_MENU_DESC"].ToString();
                    var column1 = reader["COLUMN_1"]?.ToString() ?? string.Empty;
                    var column2 = reader["COLUMN_2"]?.ToString() ?? string.Empty;
                    var column3 = reader["COLUMN_3"]?.ToString() ?? string.Empty;
                    var column4 = reader["COLUMN_4"]?.ToString() ?? string.Empty;
                    reportData.Add((subMenuId, subMenuDesc, column1, column2, column3, column4));
                }
            }

            // Now execute count queries for each sub-menu
            foreach (var item in reportData)
            {
                var cleanDesc = RemoveContentInsideBrackets(item.SubMenuDesc);

                var count1 = await GetCountValueAsync(connection, item.Column1, cancellationToken);
                var count2 = await GetCountValueAsync(connection, item.Column2, cancellationToken);
                var count3 = await GetCountValueAsync(connection, item.Column3, cancellationToken);
                var count4 = await GetCountValueAsync(connection, item.Column4, cancellationToken);

                result.Add(new
                {
                    SubMenuId = item.SubMenuId,
                    Description = cleanDesc,
                    In0To2Days = count1,
                    In2To5Days = count2,
                    In5To10Days = count3,
                    Above10Days = count4
                });
            }

            return result;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }

    private async Task<int> GetCountValueAsync(System.Data.Common.DbConnection connection, string query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(query))
            return 0;

        try
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = query;

            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            int count = 0;
            while (await reader.ReadAsync(cancellationToken))
            {
                count++;
            }
            return count;
        }
        catch
        {
            return 0;
        }
    }

    private string RemoveContentInsideBrackets(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return Regex.Replace(input, "\\([^)]*\\)", string.Empty).Trim();
    }
}
