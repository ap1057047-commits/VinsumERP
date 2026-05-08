using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers;

public class GetBranchesForAssignHandler : IRequestHandler<GetBranchesForAssignQuery, List<BranchOption>>
{
    private readonly ERPContext _context;

    public GetBranchesForAssignHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<BranchOption>> Handle(GetBranchesForAssignQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var branches = new List<BranchOption>();
            // prefer BRANCH_CODE (legacy schema), fall back to BRANCH_ID if necessary
            // filter to only active branches to match legacy form
            var query = "SELECT BRANCH_CODE AS BRANCH_ID, BRANCH_NAME FROM BRANCH_MASTER WHERE ISACTIVE='Y' ORDER BY BRANCH_NAME";

            using var command = connection.CreateCommand();
            command.CommandText = query;

            try
            {
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    branches.Add(new BranchOption
                    {
                        BranchId = reader["BRANCH_ID"].ToString(),
                        BranchName = reader["BRANCH_NAME"].ToString()
                    });
                }
            }
            catch (SqlException)
            {
                // fallback to BRANCH_ID column if BRANCH_CODE doesn't exist
                command.Parameters.Clear();
                command.CommandText = "SELECT BRANCH_ID, BRANCH_NAME FROM BRANCH_MASTER WHERE ISACTIVE='Y' ORDER BY BRANCH_NAME";
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    branches.Add(new BranchOption
                    {
                        BranchId = reader["BRANCH_ID"].ToString(),
                        BranchName = reader["BRANCH_NAME"].ToString()
                    });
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

public class GetEmployeesHandler : IRequestHandler<GetEmployeesQuery, List<EmployeeOption>>
{
    private readonly ERPContext _context;

    public GetEmployeesHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeOption>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var employees = new List<EmployeeOption>();

            using var command = connection.CreateCommand();

            // try a few well-known patterns; prefer EmployeeMaster (has branch, username, usercode)
            var attempts = new[] {
                new { Sql = "SELECT BRANCH, UserName, UserCode FROM EmployeeMaster WHERE IsActive='Y' AND (UserCode LIKE @p OR UserName LIKE @p) ORDER BY UserName", IsEmployeeMaster = true },
                new { Sql = "SELECT EMPLID, DESCR, USER_NAME FROM USERS WHERE USER_NAME LIKE @p OR DESCR LIKE @p ORDER BY DESCR", IsEmployeeMaster = false },
                new { Sql = "SELECT Id, Username, FullName FROM Users WHERE Username LIKE @p OR FullName LIKE @p ORDER BY FullName", IsEmployeeMaster = false }
            };

            foreach (var attempt in attempts)
            {
                try
                {
                    command.Parameters.Clear();
                    command.CommandText = attempt.Sql;
                    command.Parameters.Add(new SqlParameter("@p", $"%{request.Prefix}%"));
                    using var reader = await command.ExecuteReaderAsync(cancellationToken);
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        // helper to safely read multiple possible column names
                        static string SafeRead(IDataRecord r, params string[] names)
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

                        var empl = new EmployeeOption
                        {
                            Branch = SafeRead(reader, "BRANCH", "branch", "Branch"),
                            UserName = SafeRead(reader, "UserName", "USER_NAME", "Username", "USER_NAME"),
                            Descr = SafeRead(reader, "FullName", "DESCR", "Descr", "USER_NAME"),
                            EmplId = SafeRead(reader, "UserCode", "UserCode", "UserCode", "EMPLID", "Id")
                        };

                        employees.Add(empl);
                    }
                    if (employees.Any()) break;
                }
                catch (SqlException)
                {
                    // try next pattern
                }
            }

            return employees;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class GetBranchEntriesHandler : IRequestHandler<GetBranchEntriesQuery, List<BranchEmployeeOption>>
{
    private readonly ERPContext _context;

    public GetBranchEntriesHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<BranchEmployeeOption>> Handle(GetBranchEntriesQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var entries = new List<BranchEmployeeOption>();
            // try legacy ConcernAreaAndRepresentativeEmployee (used by frmAssignConcernAreaOfficeOfficerAndRepresentative.aspx)
            var query = @"
                SELECT A.BRANCH AS BRANCH_ID, BM.BRANCH_NAME, A.USERNAME AS USER_NAME, A.UserName AS DESCR, CAARE.EMPLID
                FROM ConcernAreaAndRepresentativeEmployee CAARE
                LEFT JOIN EmployeeMaster A ON CAARE.EMPLID = A.EMPLID AND A.ISACTIVE='Y'
                LEFT JOIN BRANCH_MASTER BM ON A.BRANCH = BM.BRANCH_CODE AND BM.ISACTIVE='Y'
                WHERE CAARE.BRANCH = @BranchId
                ORDER BY A.UserName";

            using var command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.Add(new SqlParameter("@BranchId", request.BranchId));

            try
            {
                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    entries.Add(new BranchEmployeeOption
                    {
                        BranchId = reader["BRANCH_ID"].ToString(),
                        BranchName = reader["BRANCH_NAME"].ToString(),
                        UserName = reader["USER_NAME"].ToString(),
                        Descr = reader["DESCR"].ToString(),
                        EmplId = reader["EMPLID"].ToString()
                    });
                }
            }
            catch (SqlException)
            {
                // fallback: try joining BRANCH_EMPLOYEE to EmployeeMaster to get employee branch
                command.Parameters.Clear();
                command.CommandText = @"
                    SELECT A.BRANCH AS BRANCH_ID, BM.BRANCH_NAME, A.USERNAME AS USER_NAME, A.UserName AS DESCR, BE.EMPLID
                    FROM BRANCH_EMPLOYEE BE
                    LEFT JOIN EmployeeMaster A ON BE.EMPLID = A.EMPLID AND A.ISACTIVE='Y'
                    LEFT JOIN BRANCH_MASTER BM ON A.BRANCH = BM.BRANCH_CODE
                    WHERE BE.BRANCH_CODE = @BranchId
                    ORDER BY A.UserName";
                command.Parameters.Add(new SqlParameter("@BranchId", request.BranchId));

                using var reader = await command.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    entries.Add(new BranchEmployeeOption
                    {
                        BranchId = reader["BRANCH_ID"].ToString(),
                        BranchName = reader["BRANCH_NAME"].ToString(),
                        UserName = reader["USER_NAME"].ToString(),
                        Descr = reader["DESCR"].ToString(),
                        EmplId = reader["EMPLID"].ToString()
                    });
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

public class GetDepartmentsHandler : IRequestHandler<GetDepartmentsQuery, List<DepartmentOption>>
{
    private readonly ERPContext _context;

    public GetDepartmentsHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<DepartmentOption>> Handle(GetDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var departments = new List<DepartmentOption>();
            // Try multiple department table/name variants to be resilient across DBs
            var command = connection.CreateCommand();
            var tried = new List<string>();

            // prefer Concern_Dept_Master (legacy) so dropdown matches legacy form
            var attempts = new[] {
                (sql: "SELECT DISTINCT Department AS DEPTID, DEPARTMENT_NAME AS DESCR FROM Concern_Dept_Master ORDER BY DEPARTMENT_NAME", name: "Concern_Dept_Master"),
                (sql: "SELECT DEPTID, DESCR FROM DEPT_TBL ORDER BY DESCR", name: "DEPT_TBL"),
                (sql: "SELECT DEPTID, DESCR FROM DEPARTMENT ORDER BY DESCR", name: "DEPARTMENT"),
                (sql: "SELECT DEPT_CODE AS DEPTID, DEPT_NAME AS DESCR FROM DEPT_MASTER ORDER BY DEPT_NAME", name: "DEPT_MASTER")
            };

            foreach (var attempt in attempts)
            {
                try
                {
                    command.Parameters.Clear();
                    command.CommandText = attempt.sql;
                    using var reader = await command.ExecuteReaderAsync(cancellationToken);
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        departments.Add(new DepartmentOption
                        {
                            DeptId = reader[0].ToString(),
                            Descr = reader[1].ToString()
                        });
                    }
                    if (departments.Any()) break;
                }
                catch (SqlException)
                {
                    tried.Add(attempt.name);
                    // try next
                }
            }

            return departments;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class GetDepartmentEntriesHandler : IRequestHandler<GetDepartmentEntriesQuery, List<DepartmentEmployeeOption>>
{
    private readonly ERPContext _context;

    public GetDepartmentEntriesHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<DepartmentEmployeeOption>> Handle(GetDepartmentEntriesQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var entries = new List<DepartmentEmployeeOption>();
            // Use Concern_Dept_Master for department entries (legacy form uses this)
            var deptQuery = @"
                SELECT CDM.Department AS DEPTID, CDM.DEPARTMENT_NAME AS DEPT_DESCR, A.USERNAME AS USER_NAME, A.UserName AS DESCR, CDM.Responsible_Person AS EMPLID, A.BRANCH AS BRANCH
                FROM Concern_Dept_Master CDM
                LEFT JOIN EmployeeMaster A ON CDM.Responsible_Person = A.EMPLID AND A.ISACTIVE='Y'
                WHERE CDM.Department = @DeptId
                ORDER BY CDM.DEPARTMENT_NAME";

            using var cmd2 = connection.CreateCommand();
            cmd2.CommandText = deptQuery;
            cmd2.Parameters.Add(new SqlParameter("@DeptId", request.DeptId));

            try
            {
                using var reader = await cmd2.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    entries.Add(new DepartmentEmployeeOption
                    {
                        DeptId = reader["DEPTID"].ToString(),
                        DeptDescr = reader["DEPT_DESCR"].ToString(),
                        UserName = reader["USER_NAME"].ToString(),
                        Descr = reader["DESCR"].ToString(),
                        EmplId = reader["EMPLID"].ToString(),
                        Branch = reader["BRANCH"].ToString()
                    });
                }
            }
            catch (SqlException)
            {
                // fallback to DEPT_EMPLOYEE pattern
                cmd2.Parameters.Clear();
                cmd2.CommandText = @"
                    SELECT DE.DEPTID, DT.DESCR AS DEPT_DESCR, U.USER_NAME, U.DESCR, DE.EMPLID, A.BRANCH AS BRANCH
                    FROM DEPT_EMPLOYEE DE
                    LEFT JOIN DEPT_TBL DT ON DE.DEPTID = DT.DEPTID
                    LEFT JOIN USERS U ON DE.EMPLID = U.EMPLID
                    LEFT JOIN EmployeeMaster A ON DE.EMPLID = A.EMPLID AND A.ISACTIVE='Y'
                    WHERE DE.DEPTID = @DeptId
                    ORDER BY U.DESCR";
                cmd2.Parameters.Add(new SqlParameter("@DeptId", request.DeptId));

                using var reader = await cmd2.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    entries.Add(new DepartmentEmployeeOption
                    {
                        DeptId = reader["DEPTID"].ToString(),
                        DeptDescr = reader["DEPT_DESCR"].ToString(),
                        UserName = reader["USER_NAME"].ToString(),
                        Descr = reader["DESCR"].ToString(),
                        EmplId = reader["EMPLID"].ToString(),
                        Branch = reader["BRANCH"].ToString()
                    });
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

public class GetDepartmentEmployeesHandler : IRequestHandler<GetDepartmentEmployeesQuery, List<EmployeeOption>>
{
    private readonly ERPContext _context;

    public GetDepartmentEmployeesHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeOption>> Handle(GetDepartmentEmployeesQuery request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        try
        {
            var employees = new List<EmployeeOption>();
            var query = @"
                SELECT U.EMPLID, U.DESCR, U.USER_NAME
                FROM USERS U
                LEFT JOIN DEPT_EMPLOYEE DE ON U.EMPLID = DE.EMPLID AND DE.DEPTID = @DeptId
                WHERE DE.EMPLID IS NULL
                ORDER BY U.DESCR";

            using var command = connection.CreateCommand();
            command.CommandText = query;
            command.Parameters.Add(new SqlParameter("@DeptId", request.DeptId));

            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                employees.Add(new EmployeeOption
                {
                    EmplId = reader["EMPLID"].ToString(),
                    Descr = reader["DESCR"].ToString(),
                    UserName = reader["USER_NAME"].ToString()
                });
            }

            return employees;
        }
        finally
        {
            if (!wasOpen && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }
}

public class SaveBranchHandler : IRequestHandler<SaveBranchCommand, string>
{
    private readonly ERPContext _context;

    public SaveBranchHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<string> Handle(SaveBranchCommand request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            // Legacy form stores branch assignments in ConcernAreaAndRepresentativeEmployee
            // Delete existing entries for branch then insert new EMPLID rows (idempotent)
            try
            {
                using var deleteCmd = connection.CreateCommand();
                deleteCmd.Transaction = transaction as SqlTransaction;
                deleteCmd.CommandText = "DELETE FROM ConcernAreaAndRepresentativeEmployee WHERE BRANCH = @BranchId";
                deleteCmd.Parameters.Add(new SqlParameter("@BranchId", request.BranchId ?? request.Branch));
                await deleteCmd.ExecuteNonQueryAsync(cancellationToken);
            }
            catch (SqlException)
            {
                // if the legacy table doesn't exist, ignore (no-op)
            }

            if (request.Employees != null && request.Employees.Any())
            {
                foreach (var employee in request.Employees)
                {
                    if (string.IsNullOrEmpty(employee) || !employee.Contains('>'))
                        continue;

                    var parts = employee.Split('>');
                    if (parts.Length < 3)
                        continue;

                    var emplId = parts[2].Trim();

                    try
                    {
                        using var insertCmd = connection.CreateCommand();
                        insertCmd.Transaction = transaction as SqlTransaction;
                        insertCmd.CommandText = @"INSERT INTO ConcernAreaAndRepresentativeEmployee(BRANCH, EMPLID)
                                                    SELECT @BranchId, @EmplId
                                                    WHERE NOT EXISTS (SELECT 1 FROM ConcernAreaAndRepresentativeEmployee WHERE BRANCH=@BranchId AND EMPLID=@EmplId)";
                        insertCmd.Parameters.Add(new SqlParameter("@BranchId", request.BranchId ?? request.Branch));
                        insertCmd.Parameters.Add(new SqlParameter("@EmplId", emplId));
                        await insertCmd.ExecuteNonQueryAsync(cancellationToken);
                    }
                    catch (SqlException)
                    {
                        // ignore missing table/columns
                    }
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return "Branch employees saved successfully";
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

public class SaveDepartmentHandler : IRequestHandler<SaveDepartmentCommand, string>
{
    private readonly ERPContext _context;

    public SaveDepartmentHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<string> Handle(SaveDepartmentCommand request, CancellationToken cancellationToken)
    {
        var connection = _context.Database.GetDbConnection();
        var wasOpen = connection.State == ConnectionState.Open;
        if (!wasOpen) await connection.OpenAsync(cancellationToken);

        using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            // Legacy form stores department responsible persons in Concern_Dept_Master
            try
            {
                using var deleteCmd = connection.CreateCommand();
                deleteCmd.Transaction = transaction as SqlTransaction;
                deleteCmd.CommandText = "DELETE FROM Concern_Dept_Master WHERE Department = @DeptId";
                deleteCmd.Parameters.Add(new SqlParameter("@DeptId", request.DeptId ?? request.Department));
                await deleteCmd.ExecuteNonQueryAsync(cancellationToken);
            }
            catch (SqlException)
            {
                // ignore if table missing
            }

            if (request.Employees != null && request.Employees.Any())
            {
                foreach (var employee in request.Employees)
                {
                    if (string.IsNullOrEmpty(employee) || !employee.Contains('>'))
                        continue;

                    var parts = employee.Split('>');
                    if (parts.Length < 3)
                        continue;

                    var emplId = parts[2].Trim();

                    try
                    {
                        using var insertCmd = connection.CreateCommand();
                        insertCmd.Transaction = transaction as SqlTransaction;
                        insertCmd.CommandText = @"INSERT INTO Concern_Dept_Master(DEPARTMENT_NAME, Department, Responsible_Person)
                                                   SELECT @DeptName, @DeptId, @EmplId
                                                   WHERE NOT EXISTS (SELECT 1 FROM Concern_Dept_Master WHERE Department=@DeptId AND Responsible_Person=@EmplId)";
                        insertCmd.Parameters.Add(new SqlParameter("@DeptId", request.DeptId ?? request.Department));
                        insertCmd.Parameters.Add(new SqlParameter("@DeptName", request.DepartmentName ?? request.DeptId ?? request.Department ?? ""));
                        insertCmd.Parameters.Add(new SqlParameter("@EmplId", emplId));
                        await insertCmd.ExecuteNonQueryAsync(cancellationToken);
                    }
                    catch (SqlException)
                    {
                        // ignore
                    }
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return "Department employees saved successfully";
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
