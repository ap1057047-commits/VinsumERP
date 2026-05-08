using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers;

public class SearchUsersHandler : IRequestHandler<SearchUsersQuery, List<UserOption>>
{
    private readonly ERPContext _context;

    public SearchUsersHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<UserOption>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var users = new List<UserOption>();

            using var command = connection.CreateCommand();

            var attempts = new[] {
                new { Sql = "SELECT UserCode AS EMPLID, UserName AS USER_NAME, UserName AS DESCR FROM EmployeeMaster WHERE IsActive='Y' AND (UserCode LIKE @p OR UserName LIKE @p) ORDER BY UserName", IsEmployeeMaster = true },
                new { Sql = "SELECT EMPLID, DESCR, USER_NAME FROM USERS WHERE USER_NAME LIKE @p OR DESCR LIKE @p ORDER BY DESCR", IsEmployeeMaster = false },
                new { Sql = "SELECT Id AS EMPLID, FullName AS DESCR, Username AS USER_NAME FROM Users WHERE Username LIKE @p OR FullName LIKE @p ORDER BY FullName", IsEmployeeMaster = false }
            };

            foreach (var attempt in attempts)
            {
                try
                {
                    command.Parameters.Clear();
                    command.CommandText = attempt.Sql;
                    command.Parameters.Add(new SqlParameter("@p", $"%{request.SearchTerm}%"));
                    using var reader = await command.ExecuteReaderAsync(cancellationToken);
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        static string Safe(IDataRecord r, params string[] names)
                        {
                            foreach (var n in names)
                            {
                                try
                                {
                                    var idx = r.GetOrdinal(n);
                                    var val = r.GetValue(idx);
                                    if (val != DBNull.Value) return val?.ToString() ?? "";
                                }
                                catch { }
                            }
                            return "";
                        }

                        users.Add(new UserOption
                        {
                            EmplId = Safe(reader, "EMPLID", "EMPLID", "Id"),
                            Descr = Safe(reader, "DESCR", "FullName", "USER_NAME"),
                            UserName = Safe(reader, "USER_NAME", "Username", "USER_NAME")
                        });
                    }
                    if (users.Any()) break;
                }
                catch (SqlException)
                {
                    // try next pattern
                }
            }

            return users;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class GetUserEntriesHandler : IRequestHandler<GetUserEntriesQuery, List<UserEntryItem>>
{
    private readonly ERPContext _context;

    public GetUserEntriesHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<UserEntryItem>> Handle(GetUserEntriesQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var entries = new List<UserEntryItem>();
            var primaryQuery = @"
                SELECT R.ROLENAME, R.DESCR, UR.USER_NAME
                FROM USER_ROLES UR
                LEFT JOIN ROLES R ON UR.ROLENAME = R.ROLENAME
                WHERE UR.USER_NAME = @UserName
                ORDER BY R.DESCR";

            using var command = connection.CreateCommand();

            var primaryHasRows = false;

            // Try primary USER_ROLES-based query -- if the table doesn't exist this will throw and we'll fall back
            try
            {
                command.Parameters.Clear();
                command.CommandText = primaryQuery;
                command.Parameters.Add(new SqlParameter("@UserName", request.UserName));

                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    entries.Add(new UserEntryItem
                    {
                        RoleName = reader["ROLENAME"].ToString(),
                        Descr = reader["DESCR"].ToString(),
                        UserName = reader["USER_NAME"].ToString()
                    });
                    primaryHasRows = true;
                }
            }
            catch (SqlException)
            {
                // Table or columns not present – fall through to legacy behavior below
            }

            // If primary returned no rows (or wasn't available), try legacy CM_MARKET_VEHICLE_APPROVAL pattern used by the WebForm
            if (!primaryHasRows)
            {
                try
                {
                    command.Parameters.Clear();
                    command.CommandText = @"
                            SELECT BM.BRANCH_CODE AS BranchCode, ISNULL(MVA.USER_CODE, @UserName) AS UserCode, ISNULL(MVA.APPROVAL_LEVEL,'') AS ApprovalLevel,
                                   BM.NEW_ZONE AS Zone, CASE WHEN MVA.BRANCH IS NOT NULL THEN 1 ELSE 2 END AS SrNo
                            FROM BRANCH_MASTER BM
                            LEFT JOIN CM_MARKET_VEHICLE_APPROVAL MVA ON (BM.BRANCH_CODE = MVA.BRANCH AND MVA.USER_CODE = @UserName)
                            WHERE BM.ISACTIVE = 'Y'
                            ORDER BY SrNo, BM.BRANCH_CODE";
                    command.Parameters.Add(new SqlParameter("@UserName", request.UserName));
                    using var reader2 = await command.ExecuteReaderAsync(cancellationToken);
                    while (await reader2.ReadAsync(cancellationToken))
                    {
                        entries.Add(new UserEntryItem
                        {
                            BranchCode = reader2["BranchCode"].ToString(),
                            UserCode = reader2["UserCode"].ToString(),
                            ApprovalLevel = reader2["ApprovalLevel"].ToString(),
                            Zone = reader2["Zone"].ToString(),
                            SrNo = int.TryParse(reader2["SrNo"].ToString(), out var s) ? s : 0
                        });
                    }
                }
                catch (SqlException)
                {
                    // both primary and legacy failed; return whatever we have (likely empty)
                }
            }

            return entries;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class GetBranchesForRoleHandler : IRequestHandler<GetBranchesForRoleQuery, List<BranchOption>>
{
    private readonly ERPContext _context;

    public GetBranchesForRoleHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<BranchOption>> Handle(GetBranchesForRoleQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var branches = new List<BranchOption>();
            using var command = connection.CreateCommand();

            // prefer BRANCH_CODE with ISACTIVE then fall back to BRANCH_ID
            var branchAttempts = new[] {
                "SELECT BRANCH_CODE AS BRANCH_ID, BRANCH_NAME FROM BRANCH_MASTER WHERE ISACTIVE='Y' ORDER BY BRANCH_NAME",
                "SELECT BRANCH_ID, BRANCH_NAME FROM BRANCH_MASTER WHERE ISACTIVE='Y' ORDER BY BRANCH_NAME",
                "SELECT BRANCH_ID, BRANCH_NAME FROM BRANCH_MASTER ORDER BY BRANCH_NAME"
            };

            foreach (var q in branchAttempts)
            {
                try
                {
                    command.Parameters.Clear();
                    command.CommandText = q;
                    using var reader = await command.ExecuteReaderAsync(cancellationToken);
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        branches.Add(new BranchOption
                        {
                            BranchId = reader["BRANCH_ID"].ToString(),
                            BranchName = reader["BRANCH_NAME"].ToString()
                        });
                    }
                    if (branches.Any()) break;
                }
                catch (SqlException)
                {
                    // try next
                }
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

public class GetBranchEntriesForRoleHandler : IRequestHandler<GetBranchEntriesForRoleQuery, BranchEntryResponse>
{
    private readonly ERPContext _context;

    public GetBranchEntriesForRoleHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<BranchEntryResponse> Handle(GetBranchEntriesForRoleQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var response = new BranchEntryResponse
            {
                Roles = new List<RoleItem>(),
                Branches = new List<BranchRoleItem>()
            };

            // Get all roles. Try the canonical ROLES table first; if it's missing,
            // fall back to distinct role names from BRANCH_ROLES or USER_ROLES so UI still works.
            var rolesCommand = connection.CreateCommand();
            var rolesLoaded = false;

            try
            {
                rolesCommand.CommandText = "SELECT ROLENAME, DESCR FROM ROLES ORDER BY DESCR";
                using (var reader = await rolesCommand.ExecuteReaderAsync(cancellationToken))
                {
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        response.Roles.Add(new RoleItem
                        {
                            RoleName = reader["ROLENAME"].ToString(),
                            Descr = reader["DESCR"].ToString()
                        });
                    }
                }
                rolesLoaded = response.Roles.Any();
            }
            catch (SqlException)
            {
                // ROLES table missing or inaccessible, try fallbacks below
            }

            if (!rolesLoaded)
            {
                try
                {
                    rolesCommand.Parameters.Clear();
                    rolesCommand.CommandText = "SELECT DISTINCT ROLENAME, ROLENAME AS DESCR FROM BRANCH_ROLES ORDER BY ROLENAME";
                    using var reader = await rolesCommand.ExecuteReaderAsync(cancellationToken);
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        response.Roles.Add(new RoleItem
                        {
                            RoleName = reader["ROLENAME"].ToString(),
                            Descr = reader["DESCR"].ToString()
                        });
                    }
                    rolesLoaded = response.Roles.Any();
                }
                catch (SqlException)
                {
                    // ignore and try next fallback
                }
            }

            if (!rolesLoaded)
            {
                try
                {
                    rolesCommand.Parameters.Clear();
                    rolesCommand.CommandText = "SELECT DISTINCT ROLENAME, ROLENAME AS DESCR FROM USER_ROLES ORDER BY ROLENAME";
                    using var reader = await rolesCommand.ExecuteReaderAsync(cancellationToken);
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        response.Roles.Add(new RoleItem
                        {
                            RoleName = reader["ROLENAME"].ToString(),
                            Descr = reader["DESCR"].ToString()
                        });
                    }
                }
                catch (SqlException)
                {
                    // all attempts failed; leave response.Roles empty
                }
            }

            // Get branch roles
            // Try BRANCH_ID-based branch roles first, fall back to BRANCH_CODE if necessary
            var branchQueries = new[] {
                @"SELECT BR.BRANCH_ID, BM.BRANCH_NAME, BR.ROLENAME, R.DESCR
                    FROM BRANCH_ROLES BR
                    LEFT JOIN BRANCH_MASTER BM ON BR.BRANCH_ID = BM.BRANCH_ID
                    LEFT JOIN ROLES R ON BR.ROLENAME = R.ROLENAME
                    WHERE BR.BRANCH_ID = @BranchId
                    ORDER BY R.DESCR",
                @"SELECT BR.BRANCH_CODE AS BRANCH_ID, BM.BRANCH_NAME, BR.ROLENAME, R.DESCR
                    FROM BRANCH_ROLES BR
                    LEFT JOIN BRANCH_MASTER BM ON BR.BRANCH_CODE = BM.BRANCH_CODE
                    LEFT JOIN ROLES R ON BR.ROLENAME = R.ROLENAME
                    WHERE BR.BRANCH_CODE = @BranchId
                    ORDER BY R.DESCR"
            };

            foreach (var bq in branchQueries)
            {
                try
                {
                    using var branchCommand = connection.CreateCommand();
                    branchCommand.CommandText = bq;
                    branchCommand.Parameters.Add(new SqlParameter("@BranchId", request.BranchId));
                    using (var reader = await branchCommand.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            response.Branches.Add(new BranchRoleItem
                            {
                                BranchId = reader["BRANCH_ID"].ToString(),
                                BranchName = reader["BRANCH_NAME"].ToString(),
                                RoleName = reader["ROLENAME"].ToString(),
                                Descr = reader["DESCR"].ToString()
                            });
                        }
                    }
                    if (response.Branches.Any()) break;
                }
                catch (SqlException)
                {
                    // try next
                }
            }

            // If no branch roles were found, fall back to legacy CM_MARKET_VEHICLE_APPROVAL behavior
            // to populate `Limit` and `Entries` (mirrors frmAssignRoleMktVhlRqst.aspx.cs branch view).
            if (!response.Branches.Any())
            {
                try
                {
                    using var limCmd = connection.CreateCommand();
                    limCmd.CommandText = "SELECT MAX(ISNULL([LIMIT],0)) FROM CM_MARKET_VEHICLE_APPROVAL WHERE BRANCH = @Branch";
                    limCmd.Parameters.Add(new SqlParameter("@Branch", request.BranchId));
                    var limObj = await limCmd.ExecuteScalarAsync(cancellationToken);
                    response.Limit = limObj?.ToString() ?? "0";
                }
                catch (SqlException)
                {
                    // ignore
                }

                try
                {
                    using var empCmd = connection.CreateCommand();
                    empCmd.CommandText = @"SELECT A.USERCODE AS UserCode, A.USERNAME AS UserName, ISNULL(B.APPROVAL_LEVEL,'') AS ApprovalLevel,
                        CASE WHEN ISNULL(B.APPROVAL_LEVEL,'')='1' OR ISNULL(B.APPROVAL_LEVEL,'') = '' THEN 'N' ELSE 'Y' END AS STATUS,
                        CASE WHEN B.USER_CODE IS NOT NULL THEN 1 ELSE 2 END AS SRNO
                        FROM EMPLOYEEMASTER A LEFT JOIN CM_MARKET_VEHICLE_APPROVAL B ON (A.USERCODE=B.USER_CODE AND B.BRANCH=@Branch)
                        ORDER BY SRNO, A.USERNAME";
                    empCmd.Parameters.Add(new SqlParameter("@Branch", request.BranchId));
                    using var reader = await empCmd.ExecuteReaderAsync(cancellationToken);
                    response.Entries = new List<BranchEntryItem>();
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        response.Entries.Add(new BranchEntryItem
                        {
                            UserCode = reader["UserCode"].ToString(),
                            UserName = reader["UserName"].ToString(),
                            ApprovalLevel = reader["ApprovalLevel"].ToString(),
                            Status = reader["STATUS"].ToString(),
                            SrNo = int.TryParse(reader["SRNO"].ToString(), out var s) ? s : 0
                        });
                    }
                }
                catch (SqlException)
                {
                    // ignore
                }
            }

            return response;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class SaveRoleHandler : IRequestHandler<SaveRoleCommand, string>
{
    private readonly ERPContext _context;

    public SaveRoleHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<string> Handle(SaveRoleCommand request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            // Attempt primary role tables (USER_ROLES / BRANCH_ROLES). If they don't exist
            // a SqlException will be thrown and we'll perform legacy CM_MARKET_VEHICLE_APPROVAL logic.
            try
            {
                if (request.Mode == "USER")
                {
                    var deleteQuery = "DELETE FROM USER_ROLES WHERE USER_NAME = @UserName";
                    using var deleteCommand = connection.CreateCommand();
                    deleteCommand.CommandText = deleteQuery;
                    deleteCommand.Transaction = transaction as SqlTransaction;
                    deleteCommand.Parameters.Add(new SqlParameter("@UserName", request.Identifier ?? string.Empty));
                    await deleteCommand.ExecuteNonQueryAsync(cancellationToken);

                    if (request.Items != null)
                    {
                        foreach (var item in request.Items.Where(i => i.IsChecked))
                        {
                            var insertQuery = "INSERT INTO USER_ROLES (USER_NAME, ROLENAME) VALUES (@UserName, @RoleName)";
                            using var insertCommand = connection.CreateCommand();
                            insertCommand.CommandText = insertQuery;
                            insertCommand.Transaction = transaction as SqlTransaction;
                            insertCommand.Parameters.Add(new SqlParameter("@UserName", request.Identifier ?? string.Empty));
                            insertCommand.Parameters.Add(new SqlParameter("@RoleName", item.Value ?? string.Empty));
                            await insertCommand.ExecuteNonQueryAsync(cancellationToken);
                        }
                    }
                }
                else if (request.Mode == "BRANCH")
                {
                    var deleteQuery = "DELETE FROM BRANCH_ROLES WHERE BRANCH_ID = @BranchId";
                    using var deleteCommand = connection.CreateCommand();
                    deleteCommand.CommandText = deleteQuery;
                    deleteCommand.Transaction = transaction as SqlTransaction;
                    deleteCommand.Parameters.Add(new SqlParameter("@BranchId", request.Identifier ?? string.Empty));
                    await deleteCommand.ExecuteNonQueryAsync(cancellationToken);

                    if (request.Items != null)
                    {
                        foreach (var item in request.Items.Where(i => i.IsChecked))
                        {
                            var insertQuery = "INSERT INTO BRANCH_ROLES (BRANCH_ID, ROLENAME) VALUES (@BranchId, @RoleName)";
                            using var insertCommand = connection.CreateCommand();
                            insertCommand.CommandText = insertQuery;
                            insertCommand.Transaction = transaction as SqlTransaction;
                            insertCommand.Parameters.Add(new SqlParameter("@BranchId", request.Identifier ?? string.Empty));
                            insertCommand.Parameters.Add(new SqlParameter("@RoleName", item.Value ?? string.Empty));
                            await insertCommand.ExecuteNonQueryAsync(cancellationToken);
                        }
                    }
                }
            }
            catch (SqlException)
            {
                // Fallback to legacy CM_MARKET_VEHICLE_APPROVAL logic (mirrors frmAssignRoleMktVhlRqst.aspx.cs)
                if (request.Mode == "USER")
                {
                    // identifier may contain 'CODE > NAME' — extract left side
                    var parts = (request.Identifier ?? string.Empty).Split('>');
                    string userCode = parts.Length > 0 ? parts[0].Trim() : string.Empty;

                    // delete existing entries for user
                    using (var delCmd = connection.CreateCommand())
                    {
                        delCmd.Transaction = transaction as SqlTransaction;
                        delCmd.CommandText = "DELETE FROM CM_MARKET_VEHICLE_APPROVAL WHERE USER_CODE = @UserCode";
                        delCmd.Parameters.Add(new SqlParameter("@UserCode", userCode));
                        await delCmd.ExecuteNonQueryAsync(cancellationToken);
                    }

                    if (request.Items != null)
                    {
                        foreach (var item in request.Items.Where(i => i.IsChecked))
                        {
                            var branch = item.Value ?? string.Empty;
                            var approval = item.MenuId ?? string.Empty;

                            using var insCmd = connection.CreateCommand();
                            insCmd.Transaction = transaction as SqlTransaction;
                            insCmd.CommandText = @"INSERT INTO CM_MARKET_VEHICLE_APPROVAL(TRANSACTION_NAME,ZONE,APPROVAL_LEVEL,USER_CODE,BRANCH,LIMIT)
                                VALUES('Market vehicle Request', ISNULL((SELECT NEW_ZONE FROM BRANCH_MASTER WHERE BRANCH_CODE = @Branch),''), @Approval, @UserCode, @Branch, 0)";
                            insCmd.Parameters.Add(new SqlParameter("@Branch", branch));
                            insCmd.Parameters.Add(new SqlParameter("@Approval", approval));
                            insCmd.Parameters.Add(new SqlParameter("@UserCode", userCode));
                            await insCmd.ExecuteNonQueryAsync(cancellationToken);
                        }
                    }

                    // Update limits as legacy did
                    using var updCmd = connection.CreateCommand();
                    updCmd.Transaction = transaction as SqlTransaction;
                    updCmd.CommandText = @"UPDATE A SET A.LIMIT=B.LIMIT FROM CM_MARKET_VEHICLE_APPROVAL A JOIN CM_MARKET_VEHICLE_APPROVAL B ON (A.BRANCH=B.BRANCH ) WHERE A.USER_CODE=@UserCode AND B.LIMIT =(SELECT MAX(ISNULL(C.LIMIT,0)) FROM CM_MARKET_VEHICLE_APPROVAL C WHERE C.BRANCH=C.BRANCH)";
                    updCmd.Parameters.Add(new SqlParameter("@UserCode", userCode));
                    await updCmd.ExecuteNonQueryAsync(cancellationToken);
                }
                else if (request.Mode == "BRANCH")
                {
                    var branch = request.Identifier ?? string.Empty;
                    // get zone for branch
                    string zone = string.Empty;
                    using (var zcmd = connection.CreateCommand())
                    {
                        zcmd.Transaction = transaction as SqlTransaction;
                        zcmd.CommandText = "SELECT ISNULL(NEW_ZONE,'') FROM BRANCH_MASTER WHERE BRANCH_CODE = @Branch";
                        zcmd.Parameters.Add(new SqlParameter("@Branch", branch));
                        using var rdr = await zcmd.ExecuteReaderAsync(cancellationToken);
                        if (await rdr.ReadAsync(cancellationToken)) zone = rdr.GetValue(0)?.ToString() ?? string.Empty;
                        rdr.Close();
                    }

                    if (request.Items != null)
                    {
                        foreach (var item in request.Items)
                        {
                            var user = item.Value ?? string.Empty; // user code
                            var approval = item.MenuId ?? string.Empty;
                            var limit = request.Limit ?? "0";

                            if (item.IsChecked)
                            {
                                using var insCmd = connection.CreateCommand();
                                insCmd.Transaction = transaction as SqlTransaction;
                                insCmd.CommandText = @"INSERT INTO CM_MARKET_VEHICLE_APPROVAL(TRANSACTION_NAME,ZONE,APPROVAL_LEVEL,USER_CODE,BRANCH,LIMIT)
                                    SELECT 'Market vehicle Request', @Zone, @Approval, @UserCode, @Branch, @Limit
                                    WHERE NOT EXISTS (SELECT 'X' FROM CM_MARKET_VEHICLE_APPROVAL WHERE BRANCH=@Branch AND USER_CODE=@UserCode)";
                                insCmd.Parameters.Add(new SqlParameter("@Zone", zone));
                                insCmd.Parameters.Add(new SqlParameter("@Approval", approval));
                                insCmd.Parameters.Add(new SqlParameter("@UserCode", user));
                                insCmd.Parameters.Add(new SqlParameter("@Branch", branch));
                                insCmd.Parameters.Add(new SqlParameter("@Limit", limit));
                                await insCmd.ExecuteNonQueryAsync(cancellationToken);

                                using var updCmd = connection.CreateCommand();
                                updCmd.Transaction = transaction as SqlTransaction;
                                updCmd.CommandText = "UPDATE CM_MARKET_VEHICLE_APPROVAL SET APPROVAL_LEVEL=@Approval,LIMIT=@Limit WHERE USER_CODE=@UserCode AND BRANCH=@Branch";
                                updCmd.Parameters.Add(new SqlParameter("@Approval", approval));
                                updCmd.Parameters.Add(new SqlParameter("@Limit", limit));
                                updCmd.Parameters.Add(new SqlParameter("@UserCode", user));
                                updCmd.Parameters.Add(new SqlParameter("@Branch", branch));
                                await updCmd.ExecuteNonQueryAsync(cancellationToken);
                            }
                            else
                            {
                                using var delCmd = connection.CreateCommand();
                                delCmd.Transaction = transaction as SqlTransaction;
                                delCmd.CommandText = "DELETE FROM CM_MARKET_VEHICLE_APPROVAL WHERE USER_CODE=@UserCode AND BRANCH=@Branch";
                                delCmd.Parameters.Add(new SqlParameter("@UserCode", user));
                                delCmd.Parameters.Add(new SqlParameter("@Branch", branch));
                                await delCmd.ExecuteNonQueryAsync(cancellationToken);
                            }
                        }
                    }
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return "Roles saved successfully";
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}
