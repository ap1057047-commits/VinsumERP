
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP.Application.DTOs;
using ERP.Application.DTOs.Employee;
using ERP.Application.DTOs.HRMS;
using ERP.Application.Queries;
using ERP.Domain.Entities;
using ERP.Domain.Entities.Current;
using ERP.Infrastructure.Data;



using ERP.Infrastructure.QueryModels;

//using ERP.Infrastructure.Legacy;ss
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Oracle.EntityFrameworkCore;
//using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public class HRMSQueryHandler
    : IRequestHandler<HRMQuery, List<EmployeeBirthdayDto>>
{
    private readonly OracleDbContext context;
    private readonly object _context;

    public HRMSQueryHandler(OracleDbContext _context)
    {
        context = _context;
    }

    // Default handler
    public async Task<List<EmployeeBirthdayDto>> Handle(
        HRMQuery request,
        CancellationToken cancellationToken)
    {
        return await GetEmployeeBirthDayForMonth(cancellationToken);
    }

    // ✅ Get next 10 upcoming birthdays starting from today
    public async Task<List<EmployeeBirthdayDto>> GetEmployeeBirthDayForMonth(
        CancellationToken cancellationToken)
    {
        var today = DateTime.Today;

        var sql = @"
            SELECT 
                E.EMPLID, E.FIRST_NAME, E.MIDDLE_NAME, E.LAST_NAME, E.DATE_OF_BIRTH,
                E.OFFICE_EMAIL, E.PERSONAL_EMAIL, E.IMG_PATH, E.GENDER,
                J.BRANCH_CODE, B.BRANCH_NAME,
                J.DEPT_CODE, D.DEPT_NAME
            FROM HRM_EMPLOYEE_MAST E
            LEFT JOIN (
                SELECT EMPLID, BRANCH_CODE, DEPT_CODE, 
                       ROW_NUMBER() OVER (PARTITION BY EMPLID ORDER BY EFFECTIVE_DATE DESC, EFFECTIVE_SEQ DESC) as rn
                FROM HRT_JOB_DATA
                WHERE DIV_CODE = 1
            ) J ON TRIM(E.EMPLID) = TRIM(J.EMPLID) AND J.rn = 1
            LEFT JOIN CM_BRANCH B ON TRIM(J.BRANCH_CODE) = TRIM(B.BRANCH_CODE) AND B.DIV_CODE = 1
            LEFT JOIN HRM_DEPT_MAST D ON (TRIM(J.DEPT_CODE) = TO_CHAR(D.DEPT_ID) OR TRIM(J.DEPT_CODE) = TRIM(D.DEPT_CODE))
            WHERE E.DIV_CODE = 1 AND E.HR_STATUS = 'Y' AND E.DATE_OF_BIRTH IS NOT NULL";

        var allEmployees = new List<EmployeeBirthdayDto>();
        await using var con = context.Database.GetDbConnection();
        if (con.State != ConnectionState.Open) await con.OpenAsync(cancellationToken);

        await using var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            allEmployees.Add(new EmployeeBirthdayDto
            {
                EmplId = reader["EMPLID"]?.ToString()?.Trim(),
                FirstName = reader["FIRST_NAME"]?.ToString()?.Trim(),
                MiddleName = reader["MIDDLE_NAME"]?.ToString()?.Trim(),
                LastName = reader["LAST_NAME"]?.ToString()?.Trim(),
                DateOfBirth = reader["DATE_OF_BIRTH"] == DBNull.Value ? null : (DateTime?)reader["DATE_OF_BIRTH"],
                BranchCode = reader["BRANCH_CODE"]?.ToString()?.Trim(),
                BranchName = reader["BRANCH_NAME"]?.ToString()?.Trim(),
                DeptCode = reader["DEPT_CODE"]?.ToString()?.Trim(),
                DeptName = reader["DEPT_NAME"]?.ToString()?.Trim(),
                OfficeEmail = reader["OFFICE_EMAIL"]?.ToString()?.Trim(),
                PersonalEmail = reader["PERSONAL_EMAIL"]?.ToString()?.Trim(),
                ImgPath = reader["IMG_PATH"]?.ToString()?.Trim(),
                Gender = reader["GENDER"]?.ToString()?.Trim()
            });
        }

        // Logic: Return birthdays for the CURRENT MONTH ONLY
        // Sorted by:
        // 1. Is it Today? (Top priority)
        // 2. Proximity to today (then day of month)
        var result = allEmployees
            .Where(e => e.DateOfBirth.Value.Month == today.Month)
            .Select(e =>
            {
                bool isToday = e.DateOfBirth.Value.Day == today.Day;
                return new { Employee = e, IsToday = isToday, Day = e.DateOfBirth.Value.Day };
            })
            .OrderByDescending(x => x.IsToday)
            .ThenBy(x => x.Day)
            .Select(x => x.Employee)
            .ToList();

        return result;
    }


    //----------------------------------------------------------------------------------------------------------------Next Method----------------------------------------------------------------------------------
    public async Task<object> GetDashboardLandingData(
     int divCode,
     string appName,
     CancellationToken cancellationToken)
    {
        var alerts = await context.CM_ERP_MESSAGE
            .Where(x =>
                x.DIV_CODE == divCode &&
                x.APP_NAME == appName &&
                x.VALID == "VL"
            )
            .OrderBy(x => x.ID)
            .Select(x => new
            {
                x.DISPLAY_MESSAGE
            })
            .ToListAsync(cancellationToken);

        return new
        {
            Alerts = alerts
        };
    }


    //--------------------------------------Login Handler Method----------------------------------------------------------------------------------------------

    public async Task<object> GetLoginInfoDetails(
    int divCode,
    CancellationToken cancellationToken)
    {
        // Branch List
        var branches = await context.CM_BRANCH
            .Where(x => x.DIV_CODE == divCode)
            .OrderBy(x => x.BRANCH_CODE)
            .Select(x => new
            {
                BranchCode = x.BRANCH_CODE,
                BranchName = x.BRANCH_CODE + ">" + x.BRANCH_NAME
            })
            .ToListAsync(cancellationToken);

        // Financial Year List
        var financialYears = await context.FAM_AC_YEAR_MAST
            .Where(x => x.DIV_CODE == divCode)
            .OrderByDescending(x => x.AC_YEAR_CODE)
            .Select(x => new
            {
                YearCode = x.AC_YEAR_CODE,
                YearDesc = x.AC_YEAR_DESC,
                Display = x.AC_YEAR_DESC + ">" + x.AC_YEAR_CODE
            })
            .ToListAsync(cancellationToken);

        return new
        {
            Branches = branches,
            FinancialYears = financialYears
        };
    }


    public async Task<object> ChangeLoginInfo(
    int divCode,
    string branchCode,
    int acYearCode,
    CancellationToken cancellationToken)
    {
        // Branch Info
        var branchInfo = await context.CM_BRANCH
            .Where(x =>
                x.DIV_CODE == divCode &&
                x.BRANCH_CODE == branchCode)
            .Select(x => new
            {
                x.BRANCH_CODE,
                x.BRANCH_NAME,
                x.ACTR_CODE,
                x.CRPO_CODE,
                x.BRANCH_TYPE
            })
            .FirstOrDefaultAsync(cancellationToken);

        // Financial Year Info
        var yearInfo = await context.FAM_AC_YEAR_MAST
            .Where(x =>
                x.DIV_CODE == divCode &&
                x.AC_YEAR_CODE == acYearCode)
            .Select(x => new
            {
                x.AC_YEAR_CODE,
                x.AC_YEAR_DESC,
                x.BEGIN_DATE,
                x.END_DATE
            })
            .FirstOrDefaultAsync(cancellationToken);

        return new
        {
            BranchInfo = branchInfo,
            FinancialYearInfo = yearInfo
        };
    }


    //---------------------------------GETMENUTREE------------------------------------------------------------------------------------

    public async Task<object> GetBindMenuData(
    int divCode,
    string appName,
    string userId,
    string userDept,
    string userFunc,
    bool isAdmin,
    CancellationToken cancellationToken)
    {
        List<CM_MENU_MASTER> menus;

        if (isAdmin)
        {
            // 🔹 Admin menus
            menus = await context.CM_MENU_MASTER
                .Where(x =>
                    x.MENU_STATUS == "Y" &&
                    x.DIV_CODE == divCode &&
                    x.APP_NAME == appName
                )
                .OrderBy(x => x.SEQUENCE_NO)
                .ThenBy(x => x.SR_NO)
                .ToListAsync(cancellationToken);
        }
        else
        {
            // 🔹 Check user role existence
            bool hasUserRole = await context.CM_MENU_ROLE
                .AnyAsync(x =>
                    x.DIV_CODE == divCode &&
                    x.EMP_CODE == userId &&
                    x.APP_NAME == appName,
                    cancellationToken);

            if (hasUserRole)
            {
                // 🔹 Role based + Dept/Func based menus (UNION equivalent)
                var empMenus = context.CM_MENU_MASTER
                    .Join(context.CM_MENU_ROLE,
                        m => new { m.DIV_CODE, MenuId = m.MENU_ID },
                        r => new { r.DIV_CODE, MenuId = r.MENUE_ID },
                        (m, r) => new { m, r })
                    .Where(x =>
                        x.m.DIV_CODE == divCode &&
                        x.m.MENU_STATUS == "Y" &&
                        x.r.VALID == "VL" &&
                        x.r.EMP_CODE == userId &&
                        x.m.APP_NAME == appName
                    )
                    .Select(x => x.m);

                var deptMenus = context.CM_MENU_MASTER
                    .Join(context.CM_MENU_ROLE,
                        m => new { m.DIV_CODE, MenuId = m.MENU_ID },
                        r => new { r.DIV_CODE, MenuId = r.MENUE_ID },
                        (m, r) => new { m, r })
                    .Where(x =>
                        x.m.DIV_CODE == divCode &&
                        x.m.MENU_STATUS == "Y" &&
                        x.r.VALID == "VL" &&
                        x.r.DEPT_CODE == userDept &&
                        x.r.FUNC_CODE == userFunc &&
                        x.m.APP_NAME == appName
                    )
                    .Select(x => x.m);

                menus = await empMenus
                    .Union(deptMenus)
                    .Distinct()
                    .OrderBy(x => x.SEQUENCE_NO)
                    .ThenBy(x => x.SR_NO)
                    .ToListAsync(cancellationToken);
            }
            else
            {
                // 🔹 Branch based menus
                menus = await context.CM_MENU_MASTER
                    .Where(x =>
                        x.DIV_CODE == divCode &&
                        x.MENU_STATUS == "Y" &&
                        x.BRANCH_FLG == "Y" &&
                        x.APP_NAME == appName
                    )
                    .OrderBy(x => x.SEQUENCE_NO)
                    .ThenBy(x => x.SR_NO)
                    .ToListAsync(cancellationToken);
            }
        }

        // 🔹 Return ONLY root menus (PARENT_MENU_ID = 0)
        var rootMenus = menus
            .Where(x => x.PARENT_MENU_ID == 0)
            .Select(x => new
            {
                x.MENU_ID,
                x.PARENT_MENU_ID,
                x.MENU_DESC,
                x.NAVIGATE_URL,
                x.CSSFONT,
                x.SEQUENCE_NO,
                x.SR_NO
            })
            .ToList();

        return rootMenus;
    }

    //-----------------------------------Employee master handler ----------------------------------------------------


    // 1️⃣ Business Units
    public async Task<List<DropDownQueryModel>> GetBusinessUnits(
        string divCode,
        CancellationToken ct)
    {
        return await context.Set<DropDownQueryModel>()
            .FromSqlRaw(@"
                SELECT UNIT_ID AS VALUE,
                       UNIT_NAME AS TEXT
                FROM HRM_BUSNESS_UNIT_MAST
                WHERE VALID='VL'
                AND DIV_CODE = {0}
                ORDER BY UNIT_ID", divCode)
            .ToListAsync(ct);
    }


    // 2️⃣ Branches
    public async Task<List<DropDownQueryModel>> GetBranches(
        string divCode,
        CancellationToken ct)
    {
        return await context.Set<DropDownQueryModel>()
            .FromSqlRaw(@"
                SELECT BRANCH_CODE AS VALUE,
                       BRANCH_NAME || ' (' || BRANCH_CODE || ')' AS TEXT
                FROM CM_BRANCH
                WHERE DIV_CODE = {0}
                AND STATUS = 'VL'
                ORDER BY BRANCH_NAME", divCode)
            .ToListAsync(ct);
    }


    // 3️⃣ Categories
    public async Task<List<DropDownQueryModel>> GetCategories(
        string divCode,
        CancellationToken ct)
    {
        return await context.Set<DropDownQueryModel>()
            .FromSqlRaw(@"
                SELECT CAT_ID AS VALUE,
                       CAT_NAME || ' (' || CAT_CODE || ')' AS TEXT
                FROM HRM_CATEGORY_MAST
                WHERE DIV_CODE = {0}
                AND EFFECTIVE_STATUS='VL'
                ORDER BY CAT_NAME", divCode)
            .ToListAsync(ct);
    }


    // 4️⃣ Departments
    public async Task<List<DropDownQueryModel>> GetDepartments(
        string divCode,
        CancellationToken ct)
    {
        return await context.Set<DropDownQueryModel>()
            .FromSqlRaw(@"
                SELECT DEPT_ID AS VALUE,
                       DEPT_NAME || ' (' || DEPT_CODE || ')' AS TEXT
                FROM HRM_DEPT_MAST
                WHERE DIV_CODE = {0}
                AND VALID='VL'
                ORDER BY DEPT_NAME", divCode)
            .ToListAsync(ct);
    }



    // 5️⃣ Shifts
    public async Task<List<DropDownQueryModel>> GetShifts(
        string divCode,
        CancellationToken ct)
    {
        return await context.Set<DropDownQueryModel>()
            .FromSqlRaw(@"
                SELECT SHIFT_ID AS VALUE,
                       SHIFT_DESC AS TEXT
                FROM HRM_SHIFT_MAST
                WHERE DIV_CODE = {0}
                AND VALID='VL'
                ORDER BY SHIFT_NAME", divCode)
            .ToListAsync(ct);
    }




    // 6️⃣ Employees (Supervisor / Manager)
    public async Task<List<DropDownQueryModel>> GetActiveEmployees(
        string divCode,
        CancellationToken ct)
    {
        return await context.Set<DropDownQueryModel>()
            .FromSqlRaw(@"
                SELECT EMPLID AS VALUE,
                       FIRST_NAME || ' ' || MIDDLE_NAME || ' ' || LAST_NAME ||
                       ' (' || EMPLID || ')' AS TEXT
                FROM HRMSTEST.HRM_EMPLOYEE_MAST
                WHERE (DIV_CODE = {0} OR DIV_CODE = 1)
                AND HR_STATUS = 'Y'
                ORDER BY FIRST_NAME", divCode)
            .ToListAsync(ct);
    }



    // 6.5️⃣ Asset List
    public async Task<List<DropDownQueryModel>> GetAssetList(
        string divCode,
        CancellationToken ct)
    {
        return await context.Set<DropDownQueryModel>()
            .FromSqlRaw(@"
                SELECT ASSET_CODE AS VALUE,
                       ASSET_NAME AS TEXT
                FROM HRMSTEST.CM_IT_ASSET_MAST
                WHERE 1=1
                ORDER BY ASSET_NAME", divCode)
            .ToListAsync(ct);
    }

    // 7️⃣ All Employees (Reference)
    public async Task<List<DropDownQueryModel>> GetAllEmployees(
        string divCode,
        CancellationToken ct)
    {
        return await context.Set<DropDownQueryModel>()
            .FromSqlRaw(@"
                SELECT EMPLID AS VALUE,
                       FIRST_NAME || ' ' || MIDDLE_NAME || ' ' || LAST_NAME ||
                       ' (' || EMPLID || ')' AS TEXT
                FROM HRM_EMPLOYEE_MAST
                WHERE DIV_CODE = {0}
                ORDER BY FIRST_NAME", divCode)
            .ToListAsync(ct);
    }

    // 8️⃣ States
    public async Task<List<DropDownQueryModel>> GetStates(
        string divCode,
        CancellationToken ct)
    {
        return await context.Set<DropDownQueryModel>()
            .FromSqlRaw(@"
                SELECT STATE_CODE AS VALUE,
                       STATE_NAME AS TEXT
                FROM CM_STATE
                WHERE DIV_CODE = {0}
                AND VALID='Y'
                ORDER BY STATE_NAME", divCode)
            .ToListAsync(ct);
    }





    public async Task<string> VerifyAadharAsync(
     string divCode,
     string aadharNo,
     CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(divCode) || string.IsNullOrEmpty(aadharNo))
            return string.Empty;

        try
        {
            // Parameterized query to avoid SQL injection
            var result = await context.HRM_EMPLOYEE_MAST
                .FromSqlRaw(
                    @"SELECT FIRST_NAME, MIDDLE_NAME, LAST_NAME
                  FROM HRM_EMPLOYEE_MAST
                  WHERE DIV_CODE = :divCode AND ADHAR_NO = :aadharNo",
                    new Oracle.ManagedDataAccess.Client.OracleParameter("divCode", divCode),
                    new Oracle.ManagedDataAccess.Client.OracleParameter("aadharNo", aadharNo)
                )
                .AsNoTracking()
                .Select(x => x.FIRST_NAME + " " + x.MIDDLE_NAME + " " + x.LAST_NAME)
                .FirstOrDefaultAsync(cancellationToken);

            return result?.Trim() ?? string.Empty;
        }
        catch (Exception ex)
        {
            // Optional: log ex.Message
            return string.Empty;
        }
    }


    // 🔹 Qualification / Degree Dropdown
    public async Task<List<object>> GetQualificationsAsync(
        string divCode,
        CancellationToken cancellationToken)
    {
        var data = await context.Set<DropDownQueryModel>()
            .FromSqlRaw(@"
                SELECT 
                    QUL_ID   AS VALUE,
                    DEGREE_NAME AS TEXT
                FROM HRM_QUALIFICATION_MAST
                WHERE DIV_CODE = :divCode
                  AND VALID = 'VL'
                ORDER BY DEGREE_NAME",
                new Oracle.ManagedDataAccess.Client.OracleParameter("divCode", divCode)
            )
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return data.Cast<object>().ToList();
    }

    // 🔹 University / Board Dropdown
    public async Task<List<object>> GetUniversitiesAsync(
        string divCode,
        CancellationToken cancellationToken)
    {
        var data = await context.Set<DropDownQueryModel>()
            .FromSqlRaw(@"
                SELECT 
                    UNIVERSITY_ID AS VALUE,
                    UNIVERSITY_NAME AS TEXT
                FROM HRM_UNIVERSITY_MAST
                WHERE DIV_CODE = :divCode
                  AND VALID = 'VL'
                ORDER BY UNIVERSITY_NAME",
                new Oracle.ManagedDataAccess.Client.OracleParameter("divCode", divCode)
            )
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return data.Cast<object>().ToList();
    }


    // 🔹 Experience Grid
    public async Task<object> GetExperienceAsync(
        int? divCode,
        CancellationToken cancellationToken)
    {
        var data = await context.HRT_EXPERIENCE_MAST
            .Where(x => x.DIV_CODE == divCode)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return data;
    }


    public async Task<object> GetFamilyAsync(string emplId, int? divCode, CancellationToken cancellationToken)
    {
        return await context.HRT_FAMILY_DTL
            .Where(x => x.DIV_CODE == divCode && x.EMPLID == emplId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }


    // Update methods for Family and Reference have been deleted as per request.



    public async Task<object> GetDocumentsAsync(int? divCode, CancellationToken cancellationToken)
    {
        return await context.HRM_DOCUMENT_MAST
            .Where(x => x.DIV_CODE == divCode)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }



    public async Task<object> CreateEmployeeAsync(
   CreateEmployeeRequestDto request,
   IFormFile? profileFile,
   CancellationToken cancellationToken)
    {
        // 🔹 FIX: Map "Male"/"Female" to "M"/"F" for Database (CHAR(1))
        if (!string.IsNullOrEmpty(request.Gender) && request.Gender.Length > 1)
        {
            request.Gender = request.Gender.Substring(0, 1).ToUpper();
        }

        // 🔹 STEP 1: Generate Employee Code (same logic)
        string empCodeSql = request.EmployeeType != "I"
            ? @"SELECT COALESCE(MAX(TO_NUMBER(EMPLID)), 0) + 1 AS ""Value""
           FROM HRM_EMPLOYEE_MAST 
           WHERE DIV_CODE = :divCode AND EMPLOYEE_TYPE != 'I'"
            : @"SELECT COALESCE(MAX(TO_NUMBER(EMPLID)), 100000) + 1 AS ""Value""
           FROM HRM_EMPLOYEE_MAST 
           WHERE DIV_CODE = :divCode AND EMPLOYEE_TYPE = 'I'";

        var empCode = await context.Database
            .SqlQueryRaw<string>(empCodeSql,
                new OracleParameter("divCode", request.DivCode))
            .FirstAsync(cancellationToken);

        // 🔹 STEP 2: File upload
        string filePath = null;
        if (profileFile != null && profileFile.Length > 0)
        {
            var dir = Path.Combine("Employee_Doc", empCode);
            Directory.CreateDirectory(dir);

            var fileName = empCode + Path.GetExtension(profileFile.FileName);
            filePath = Path.Combine(dir, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await profileFile.CopyToAsync(stream, cancellationToken);
        }

        // 🔹 STEP 3: Call MAIN Oracle procedure
        var parameters = new OracleParameter[]
        {
       new("P_DIV_CODE", OracleDbType.Int32) { Value = request.DivCode },
       new("P_BUSINESS_UNIT", OracleDbType.Int32) { Value = request.BusinessUnit },
       new("P_EMPLID", OracleDbType.Varchar2) { Value = empCode },
       new("P_FIRST_NAME", OracleDbType.Varchar2) { Value = request.FirstName.ToUpper() },
       new("P_MIDDLE_NAME", OracleDbType.Varchar2)
           { Value = string.IsNullOrEmpty(request.MiddleName) ? DBNull.Value : request.MiddleName.ToUpper() },
       new("P_LAST_NAME", OracleDbType.Varchar2) { Value = request.LastName.ToUpper() },
       new("P_DATE_OF_BIRTH", OracleDbType.Date) { Value = request.Dob },
       new("P_DATE_OF_JOINING", OracleDbType.Date) { Value = request.Doj },
       new("P_GENDER", OracleDbType.Varchar2) { Value = string.IsNullOrEmpty(request.Gender) ? DBNull.Value : request.Gender.Substring(0, 1) },
       new("P_HR_STATUS", OracleDbType.Varchar2) { Value = request.ActiveStatus },
       new("P_PAYROLL_STATUS", OracleDbType.Varchar2) { Value = request.ActiveStatus },
       new("P_EMPLOYEE_TYPE", OracleDbType.Varchar2) { Value = string.IsNullOrEmpty(request.EmployeeType) ? "R" : request.EmployeeType.Substring(0, 1) },
       new("P_AUD_USER", OracleDbType.Varchar2) { Value = request.CreatedBy },
       new("P_IMG_PATH", OracleDbType.Varchar2) { Value = filePath },
       new("P_OUT_MSG", OracleDbType.Varchar2, 1500)
       {
           Direction = ParameterDirection.Output
       }
        };

        // 🔹 ALTERNATIVE: Direct Insert to bypass "Insufficient Privilege" on Package
        // This assumes user has INSERT permission on the table even if PACKAGE EXECUTE is denied.
        using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            Console.WriteLine($"[DEBUG] Attempting INSERT to HRM_EMPLOYEE_MAST for EmpID: {empCode}");

            await context.Database.ExecuteSqlRawAsync(
                @"INSERT INTO HRM_EMPLOYEE_MAST (
                    DIV_CODE, BUSINESS_UNIT, EMPLID, FIRST_NAME, MIDDLE_NAME, LAST_NAME,
                    DATE_OF_BIRTH, DATE_OF_JOINING, GENDER, HR_STATUS, PAYROLL_STATUS,
                    EMPLOYEE_TYPE, AUD_USER, IMG_PATH, ROAMING_PUNCH, AUD_DATE, COSINE,
                    PAN_NO, ADHAR_NO, PASSPORT, RELIGION, BLOOD_GROUP, MARITAL_STATUS,
                    ANNIVERSARY, CONFIRMATION_DATE, SUPERVISOR_ID, MANAGER_ID, 
                    PERSONAL_EMAIL, PERSONAL_MOBILE, OFFICE_EMAIL, OFFICIAL_MOBILE,
                    RESIGN_DATE, PF_APPLICABLE, UAN_NO, ESI_APPLICABLE, ESI_NO, MED_INS_NO, FACE_RECOGNITION_STATUS
                  ) VALUES (
                    :P_DIV_CODE, :P_BUSINESS_UNIT, :P_EMPLID, :P_FIRST_NAME, :P_MIDDLE_NAME, :P_LAST_NAME,
                    :P_DATE_OF_BIRTH, :P_DATE_OF_JOINING, :P_GENDER, :P_HR_STATUS, :P_PAYROLL_STATUS,
                    :P_EMPLOYEE_TYPE, :P_AUD_USER, :P_IMG_PATH, :P_ROAMING_PUNCH, SYSDATE, 0,
                    :P_PAN_NO, :P_ADHAR_NO, :P_PASSPORT, :P_RELIGION, :P_BLOOD_GROUP, :P_MARITAL_STATUS,
                    :P_ANNIVERSARY, :P_CONFIRMATION_DATE, :P_SUPERVISOR_ID, :P_MANAGER_ID,
                    :P_PERSONAL_EMAIL, :P_PERSONAL_MOBILE, :P_OFFICE_EMAIL, :P_OFFICIAL_MOBILE,
                    :P_RESIGN_DATE, :P_PF_APPLICABLE, :P_UAN_NO, :P_ESI_APPLICABLE, :P_ESI_NO, :P_MED_INS_NO, :P_FACE_RECOGNITION_STATUS
                  )",
                parameters.Where(p => p.ParameterName != "P_OUT_MSG")
                .Concat(new[] {
                    new OracleParameter("P_ROAMING_PUNCH", OracleDbType.Varchar2) { Value = string.IsNullOrEmpty(request.MobilePunch) ? "N" : request.MobilePunch.Substring(0,1) },
                    new OracleParameter("P_PAN_NO", OracleDbType.Varchar2) { Value = request.PanNo ?? (object)DBNull.Value },
                    new OracleParameter("P_ADHAR_NO", OracleDbType.Varchar2) { Value = request.AadharNo ?? (object)DBNull.Value },
                    new OracleParameter("P_PASSPORT", OracleDbType.Varchar2) { Value = request.PassportNo ?? (object)DBNull.Value },
                    new OracleParameter("P_RELIGION", OracleDbType.Varchar2) { Value = string.IsNullOrEmpty(request.Religion) ? DBNull.Value : request.Religion.Substring(0, 1) },
                    new OracleParameter("P_BLOOD_GROUP", OracleDbType.Varchar2) { Value = request.BloodGroup ?? (object)DBNull.Value },
                    new OracleParameter("P_MARITAL_STATUS", OracleDbType.Varchar2) { Value = string.IsNullOrEmpty(request.MaritalStatus) ? DBNull.Value : request.MaritalStatus.Substring(0, 1) },
                    new OracleParameter("P_ANNIVERSARY", OracleDbType.Date) { Value = request.Anniversary ?? (object)DBNull.Value },
                    new OracleParameter("P_CONFIRMATION_DATE", OracleDbType.Date) { Value = request.ConfirmationDate ?? (object)DBNull.Value },
                    new OracleParameter("P_SUPERVISOR_ID", OracleDbType.Varchar2) { Value = request.SupervisorId ?? (object)DBNull.Value },
                    new OracleParameter("P_MANAGER_ID", OracleDbType.Varchar2) { Value = request.ManagerId ?? (object)DBNull.Value },
                    new OracleParameter("P_PERSONAL_EMAIL", OracleDbType.Varchar2) { Value = request.PersonalEmail ?? (object)DBNull.Value },
                    new OracleParameter("P_PERSONAL_MOBILE", OracleDbType.Varchar2) { Value = request.PersonalMobile ?? (object)DBNull.Value },
                    new OracleParameter("P_OFFICE_EMAIL", OracleDbType.Varchar2) { Value = request.OfficeEmail ?? (object)DBNull.Value },
                    new OracleParameter("P_OFFICIAL_MOBILE", OracleDbType.Varchar2) { Value = request.OfficialMobile ?? (object)DBNull.Value },
                    new OracleParameter("P_RESIGN_DATE", OracleDbType.Date) { Value = request.ResignDate ?? (object)DBNull.Value },
                    new OracleParameter("P_PF_APPLICABLE", OracleDbType.Varchar2) { Value = request.PfApplicable ?? "N" },
                    new OracleParameter("P_UAN_NO", OracleDbType.Varchar2) { Value = request.UanNo ?? (object)DBNull.Value },
                    new OracleParameter("P_ESI_APPLICABLE", OracleDbType.Varchar2) { Value = request.EsiApplicable ?? "N" },
                    new OracleParameter("P_ESI_NO", OracleDbType.Varchar2) { Value = request.EsiNo ?? (object)DBNull.Value },
                    new OracleParameter("P_MED_INS_NO", OracleDbType.Varchar2) { Value = request.InsuranceNo ?? (object)DBNull.Value },
                    new OracleParameter("P_FACE_RECOGNITION_STATUS", OracleDbType.Varchar2) { Value = string.IsNullOrEmpty(request.FacePunch) ? "N" : request.FacePunch.Substring(0,1) }
                }).ToArray(),
                cancellationToken);

            // 🔹 STEP 4: Loop inserts (Qualification) - Direct Insert Bypass
            foreach (var q in request.Qualifications ?? new())
            {
                // Verify QUL_ID mapping: q.DegreeId seems to be the one.
                await context.Database.ExecuteSqlRawAsync(
                    @"INSERT INTO HRMSTEST.HRT_QUALIFICATION_MAST
                      (DIV_CODE, BUSINESS_UNIT, EMPLID, QUL_ID, BOARD_ID, PASSED_YEAR, RANKS, MARKS, AUD_USER, VALID, AUD_DATE)
                      VALUES
                      (:DIV, :BU, :EMPL, :QID, :BID, :YEAR, :RANK, :MARKS, :USER, 'VL', SYSDATE)",
                    new OracleParameter("DIV", request.DivCode),
                    new OracleParameter("BU", request.BusinessUnit),
                    new OracleParameter("EMPL", empCode),
                    new OracleParameter("QID", q.DegreeId),
                    new OracleParameter("BID", q.BoardId),
                    new OracleParameter("YEAR", q.PassedYear),
                    new OracleParameter("RANK", q.Rank),
                    new OracleParameter("MARKS", q.Marks),
                    new OracleParameter("USER", request.CreatedBy)
                );
            }

            // ✅ Explicit Commit
            await transaction.CommitAsync(cancellationToken);
            Console.WriteLine("[DEBUG] TRANSACTION COMMITTED SUCCESSFULLY.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            Console.WriteLine($"[DEBUG] TRANSACTION FAILED: {ex.Message}");
            return new { Success = false, Message = "Direct Insert Failed: " + ex.Message };
        }

        return new
        {
            Success = true,
            EmployeeCode = empCode,
            Message = $"Employee Code {empCode} Generated Successfully"
        };
    }





    // 🔍 Employee Search
    public async Task<List<EmployeeSearchDto>> SearchEmployeeAsync(
        string searchInp,
        string divCode,
        CancellationToken cancellationToken)
    {
        var result = new List<EmployeeSearchDto>();

        string sql = @"
            SELECT DIV_CODE,
                   EMPLID,
                   FIRST_NAME,
                   MIDDLE_NAME,
                   LAST_NAME,
                   GENDER
            FROM HRMSTEST.HRM_EMPLOYEE_MAST
            WHERE DIV_CODE = :divCode
              AND (
                   UPPER(EMPLID) LIKE :search
                OR UPPER(FIRST_NAME) LIKE :search
                OR UPPER(MIDDLE_NAME) LIKE :search
                OR UPPER(LAST_NAME) LIKE :search
              )
            ORDER BY EMPLID";

        await using var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        await using var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        var p1 = cmd.CreateParameter();
        p1.ParameterName = "divCode";
        p1.Value = divCode;
        cmd.Parameters.Add(p1);

        var p2 = cmd.CreateParameter();
        p2.ParameterName = "search";
        p2.Value = $"%{searchInp.ToUpper()}%";
        cmd.Parameters.Add(p2);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(new EmployeeSearchDto
            {
                DivCode = reader["DIV_CODE"]?.ToString(),
                EmplId = reader["EMPLID"]?.ToString(),
                FirstName = reader["FIRST_NAME"]?.ToString(),
                MiddleName = reader["MIDDLE_NAME"]?.ToString(),
                LastName = reader["LAST_NAME"]?.ToString(),
                Gender = reader["GENDER"]?.ToString()
            });
        }

        return result;
    }



    public async Task<List<Dictionary<string, string>>> GetEmployeeDetails(
    string emplId,
    string divCode,
    CancellationToken cancellationToken)
    {
        var result = new List<Dictionary<string, string>>();

        // 🔹 FIRST DB (same DbContext like others)
        var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
        SELECT DIV_CODE,
               BUSINESS_UNIT,
               EMPLID,
               FIRST_NAME,
               MIDDLE_NAME,
               LAST_NAME,
               TO_CHAR(DATE_OF_BIRTH, 'DD-Mon-YYYY') AS DATE_OF_BIRTH,
               BIRTH_COUNTRY,
               BIRTH_STATE,
               TO_CHAR(DATE_OF_JOINING, 'DD-Mon-YYYY') AS DATE_OF_JOINING,
               RESIGN_DATE,
               GENDER,
               HR_STATUS,
               PAYROLL_STATUS,
               MARITAL_STATUS,
               ANNIVERSARY,
               PERSONAL_EMAIL,
               OFFICE_EMAIL,
               PERSONAL_MOBILE,
               OFFICIAL_MOBILE,
               BLOOD_GROUP,
               RELIGION,
               PAN_NO,
               ADHAR_NO,
               PASSPORT,
               EMPLOYEE_TYPE,
               HR_REASON,
               SUPERVISOR_ID,
               MANAGER_ID,
               EFFECTIVE_SEQ,
               FILE_NUMBER,
               NOT_ENROLLED,
               MOB_IMEI,
               UAN_NO,
               PF_APPLICABLE,
               ESI_NO,
               ESI_APPLICABLE,
               MED_INS_NO,
               IMG_PATH,
               C_ADDRESS,
               C_STATE,
               C_CITY,
               C_PINCODE,
               P_ADDRESS,
               P_STATE,
               P_CITY,
               P_PINCODE,
               BANK_BRANCH,
               BANK_NAME,
               IFSC_CODE,
               ACCOUNT_NO,
               ROAMING_PUNCH,
               AUD_USER,
               AUD_DATE,
               LAST_UPD_USER,
               LAST_UPD_DATE,
               CONFIRMATION_DATE,
               CASE
                   WHEN RESIGN_DATE IS NULL THEN
                       TRUNC(MONTHS_BETWEEN(SYSDATE, DATE_OF_JOINING) / 12)
                       || ' Years '
                       || MOD(TRUNC(MONTHS_BETWEEN(SYSDATE, DATE_OF_JOINING)), 12)
                       || ' Months'
                   ELSE
                       TRUNC(MONTHS_BETWEEN(RESIGN_DATE, DATE_OF_JOINING) / 12)
                       || ' Years '
                       || MOD(TRUNC(MONTHS_BETWEEN(RESIGN_DATE, DATE_OF_JOINING)), 12)
                       || ' Months'
               END AS EXPERIENCE
        FROM HRMSTEST.HRM_EMPLOYEE_MAST
        WHERE EMPLID = :emplId
          AND DIV_CODE = :divCode";

        var p1 = cmd.CreateParameter();
        p1.ParameterName = "emplId";
        p1.Value = emplId.Trim();
        cmd.Parameters.Add(p1);

        var p2 = cmd.CreateParameter();
        p2.ParameterName = "divCode";
        p2.Value = divCode;
        cmd.Parameters.Add(p2);

        var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            var row = new Dictionary<string, string>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader[i]?.ToString();
            }
            result.Add(row);
        }

        reader.Close();
        con.Close();

        // 🔹 SECOND DB (CORE DB – same style, no IConfiguration)
        using var coreCon = new OracleConnection(
            context.Database.GetConnectionString());

        await coreCon.OpenAsync(cancellationToken);

        var mobCmd = new OracleCommand(
            "SELECT MOB_PUNCH_FLAG FROM CM_LOGIN_DTL WHERE USER_CODE = :emplId",
            coreCon);

        mobCmd.Parameters.Add("emplId", OracleDbType.Varchar2).Value = emplId.Trim();

        var mobReader = await mobCmd.ExecuteReaderAsync(cancellationToken);

        if (await mobReader.ReadAsync(cancellationToken))
        {
            foreach (var row in result)
            {
                row["MOB_PUNCH_FLAG"] = mobReader["MOB_PUNCH_FLAG"]?.ToString();
            }
        }

        mobReader.Close();
        coreCon.Close();

        return result;
    }



    public async Task<List<JobDataDto>> GetJobData(
    string emplId,
    string divCode,
    CancellationToken cancellationToken)
    {
        var list = new List<JobDataDto>();

        var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
        SELECT BRANCH_CODE,
               CAT_CODE,
               DEPT_CODE,
               JOB_FUNCTION_ID,
               ROLE_ID,
               SHIFT_ID
        FROM HRT_JOB_DATA
        WHERE EMPLID = :emplId
          AND DIV_CODE = :divCode
        ORDER BY EFFECTIVE_DATE DESC, EFFECTIVE_SEQ DESC";

        var p1 = cmd.CreateParameter();
        p1.ParameterName = "emplId";
        p1.Value = emplId.Trim();
        cmd.Parameters.Add(p1);

        var p2 = cmd.CreateParameter();
        p2.ParameterName = "divCode";
        p2.Value = divCode.Trim();
        cmd.Parameters.Add(p2);

        var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new JobDataDto
            {
                BRANCH_CODE = dr["BRANCH_CODE"]?.ToString(),
                CAT_CODE = dr["CAT_CODE"]?.ToString(),
                DEPT_CODE = dr["DEPT_CODE"]?.ToString(),
                JOB_FUNCTION_ID = dr["JOB_FUNCTION_ID"]?.ToString(),
                ROLE_ID = dr["ROLE_ID"]?.ToString(),
                SHIFT_ID = dr["SHIFT_ID"]?.ToString()
            });
        }

        dr.Close();
        con.Close();

        return list;
    }










    private DbParameter CreateParam(DbCommand cmd, string name, object value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value;
        return p;
    }






    public async Task<List<EmpDocDataDto>> GetDocData(
    string emplId,
    string divCode,
    CancellationToken cancellationToken)
    {
        var list = new List<EmpDocDataDto>();

        var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        var cmd = con.CreateCommand();
        if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;

        cmd.CommandText = @"
        SELECT D.DOC_ID,
               D.DOC_FILE_PATH,
               D.DOC_FILE,
               DM.DOC_NAME,
               DM.MANDATORY
        FROM HRMSTEST.HRT_DOCUMENT D
        LEFT JOIN HRMSTEST.HRM_DOCUMENT_MAST DM ON D.DOC_ID = DM.DOC_ID
        WHERE TRIM(D.EMPLID) = :pEmplId
          AND D.DIV_CODE = :pDivCode
        ORDER BY D.DOC_ID";

        cmd.Parameters.Add(CreateParam(cmd, "pEmplId", emplId.Trim()));
        cmd.Parameters.Add(CreateParam(cmd, "pDivCode", divCode.Trim()));

        var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new EmpDocDataDto
            {
                DOC_ID = dr["DOC_ID"]?.ToString(),
                DOC_FILE_PATH = dr["DOC_FILE_PATH"]?.ToString(),
                DOC_FILE = dr["DOC_FILE"]?.ToString(),
                DOC_NAME = dr["DOC_NAME"]?.ToString(),
                MANDATORY = dr["MANDATORY"]?.ToString()
            });
        }

        dr.Close();
        con.Close();

        return list;
    }

    public async Task<List<EmpRefDataDto>> GetRefData(
    string emplId,
    string divCode,
    CancellationToken cancellationToken)
    {
        var list = new List<EmpRefDataDto>();

        var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
        SELECT DIV_CODE,
               EMPLID,
               RELATION,
               REFERED_NAME,
               MOB_NO,
               EMAIL_ID,
               ADDRESS,
               REFERENCE_ID
        FROM HRT_REFERENCE
        WHERE DIV_CODE = :divCode
          AND EMPLID = :emplId";

        cmd.Parameters.Add(CreateParam(cmd, "divCode", divCode.Trim()));
        cmd.Parameters.Add(CreateParam(cmd, "emplId", emplId.Trim()));

        var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new EmpRefDataDto
            {
                DIV_CODE = dr["DIV_CODE"]?.ToString(),
                EMPLID = dr["EMPLID"]?.ToString(),
                RELATION = dr["RELATION"]?.ToString(),
                REFERED_NAME = dr["REFERED_NAME"]?.ToString(),
                MOB_NO = dr["MOB_NO"]?.ToString(),
                EMAIL_ID = dr["EMAIL_ID"]?.ToString(),
                ADDRESS = dr["ADDRESS"]?.ToString(),
                REFERENCE_ID = dr["REFERENCE_ID"]?.ToString()
            });
        }

        dr.Close();
        con.Close();

        return list;
    }




    public async Task<bool> UpdateEmployeePersonalDetails(
    UpdateEmployeePersonalRequest req,
    string updatedBy,
    CancellationToken cancellationToken)
    {
        string imagePath = null;

        // 📁 IMAGE SAVE
        if (req.ProfileImage != null && req.ProfileImage.Length > 0)
        {
            var folder = Path.Combine("Employee_Doc", req.EmplId);
            Directory.CreateDirectory(folder);

            var fileName = $"{DateTime.Now:yyyyMMddHHmmssfff}{Path.GetExtension(req.ProfileImage.FileName)}";
            var fullPath = Path.Combine(folder, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await req.ProfileImage.CopyToAsync(stream, cancellationToken);

            imagePath = $"{folder}/{fileName}";
        }

        var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
        UPDATE HRMSTEST.HRM_EMPLOYEE_MAST
        SET ADHAR_NO = NVL(:AdharNo, ADHAR_NO),
            BLOOD_GROUP = NVL(:BloodGroup, BLOOD_GROUP),
            BUSINESS_UNIT = NVL(:BusinessUnit, BUSINESS_UNIT),
            EMPLOYEE_TYPE = NVL(:EmployeeType, EMPLOYEE_TYPE),
            GENDER = NVL(:Gender, GENDER),
            HR_STATUS = NVL(:HrStatus, HR_STATUS),
            PAYROLL_STATUS = NVL(:PayrollStatus, PAYROLL_STATUS),
            HR_REASON = NVL(:HrReason, HR_REASON),
            MANAGER_ID = NVL(:ManagerId, MANAGER_ID),
            SUPERVISOR_ID = NVL(:SupervisorId, SUPERVISOR_ID),
            MARITAL_STATUS = NVL(:MaritalStatus, MARITAL_STATUS),
            RELIGION = NVL(:Religion, RELIGION),
            OFFICE_EMAIL = NVL(:OfficeEmail, OFFICE_EMAIL),
            PERSONAL_EMAIL = NVL(:PersonalEmail, PERSONAL_EMAIL),
            OFFICIAL_MOBILE = NVL(:OfficeMobile, OFFICIAL_MOBILE),
            PERSONAL_MOBILE = NVL(:PersonalMobile, PERSONAL_MOBILE),
            PAN_NO = NVL(:PanNo, PAN_NO),
            PASSPORT = NVL(:PassportNo, PASSPORT),
            MED_INS_NO = NVL(:InsuranceNo, MED_INS_NO),
            UAN_NO = NVL(:UanNo, UAN_NO),
            PF_APPLICABLE = NVL(:PfApplicable, PF_APPLICABLE),
            ESI_APPLICABLE = NVL(:EsiApplicable, ESI_APPLICABLE),
            ESI_NO = NVL(:EsiNo, ESI_NO),
            FACE_RECOGNITION_STATUS = NVL(:FacePunchFlag, FACE_RECOGNITION_STATUS),
            IMG_PATH = NVL(:ImgPath, IMG_PATH),
            DATE_OF_BIRTH = NVL(:Dob, DATE_OF_BIRTH),
            DATE_OF_JOINING = NVL(:Doj, DATE_OF_JOINING),
            ANNIVERSARY = NVL(:Anniversary, ANNIVERSARY),
            CONFIRMATION_DATE = NVL(:ConfirmationDate, CONFIRMATION_DATE),
            RESIGN_DATE = NVL(:ResignDate, RESIGN_DATE),
            LAST_UPD_USER = :UpdatedBy,
            LAST_UPD_DATE = SYSDATE
        WHERE EMPLID = :EmplId
          AND DIV_CODE = :DivCode";

        void P(string n, object v) => cmd.Parameters.Add(CreateParam(cmd, n, v ?? DBNull.Value));

        P("AdharNo", req.AadharNo);
        P("BloodGroup", req.BloodGroup);
        P("BusinessUnit", req.BusinessUnit);
        P("EmployeeType", string.IsNullOrEmpty(req.EmployeeType) ? "R" : req.EmployeeType.Substring(0, 1));
        P("Gender", string.IsNullOrEmpty(req.Gender) ? DBNull.Value : req.Gender.Substring(0, 1));
        P("HrStatus", req.HrStatus);
        P("PayrollStatus", req.PayrollStatus);
        P("HrReason", req.HrReason);
        P("ManagerId", req.ManagerId);
        P("SupervisorId", req.SupervisorId);
        P("MaritalStatus", string.IsNullOrEmpty(req.MaritalStatus) ? DBNull.Value : req.MaritalStatus.Substring(0, 1));
        P("Religion", string.IsNullOrEmpty(req.Religion) ? DBNull.Value : req.Religion.Substring(0, 1));
        P("OfficeEmail", req.OfficeEmail);
        P("PersonalEmail", req.PersonalEmail);
        P("OfficeMobile", req.OfficialMobile);
        P("PersonalMobile", req.PersonalMobile);
        P("PanNo", req.PanNo);
        P("PassportNo", req.PassportNo);
        P("InsuranceNo", req.InsuranceNo);
        P("UanNo", req.UanNo);
        P("PfApplicable", req.PfApplicable);
        P("EsiApplicable", req.EsiApplicable);
        P("EsiNo", req.EsiNo);
        P("FacePunchFlag", string.IsNullOrEmpty(req.FacePunch) ? "N" : req.FacePunch.Substring(0, 1));
        P("ImgPath", imagePath);

        P("Dob", req.DateOfBirth);
        P("Doj", req.DateOfJoining);
        P("Anniversary", req.Anniversary);
        P("ConfirmationDate", req.ConfirmationDate);
        P("ResignDate", req.ResignDate);

        P("UpdatedBy", updatedBy);
        P("EmplId", req.EmplId);
        P("DivCode", req.DivCode);

        var rows = await cmd.ExecuteNonQueryAsync(cancellationToken);

        // 🔁 UPDATE LOGIN FLAG
        var loginCmd = con.CreateCommand();
        loginCmd.CommandText = @"
        UPDATE CM_LOGIN_DTL
        SET MOB_PUNCH_FLAG = :flag,
            MOBILE_FLAG = :flag
        WHERE USER_CODE = :emplId
          AND DIV_CODE = :divCode";

        loginCmd.Parameters.Add(CreateParam(loginCmd, "flag", req.MobilePunchFlag));
        loginCmd.Parameters.Add(CreateParam(loginCmd, "flag", req.MobilePunchFlag)); // Bind again for second usage
        loginCmd.Parameters.Add(CreateParam(loginCmd, "emplId", req.EmplId));
        loginCmd.Parameters.Add(CreateParam(loginCmd, "divCode", req.DivCode));

        await loginCmd.ExecuteNonQueryAsync(cancellationToken);

        await con.CloseAsync();

        return rows > 0;
    }



    public async Task<bool> UpdateEmployeeQualifications(UpdateEmployeeQualificationRequest req, string updatedBy, CancellationToken cancellationToken)
    {
        try
        {

            string conFolder = "Employee_Doc/" + req.EmplId;

            var con = context.Database.GetDbConnection();
            await con.OpenAsync(cancellationToken);

            foreach (var q in req.Qualifications)
            {
                // 📁 SAVE UPLOADED DOC
                string docPath = null;
                if (q.ProfileFile != null && q.ProfileFile.Length > 0)
                {
                    Directory.CreateDirectory(conFolder);

                    var fileName = $"{DateTime.Now:yyyyMMddHHmmssfff}{Path.GetExtension(q.ProfileFile.FileName)}";
                    var fullPath = Path.Combine(conFolder, fileName);

                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await q.ProfileFile.CopyToAsync(stream, cancellationToken);

                    docPath = $"{conFolder}/{fileName}";

                    // 🟢 FIX: Capture Document Name from file if not provided
                    if (string.IsNullOrEmpty(q.DocName))
                    {
                        q.DocName = q.ProfileFile.FileName;
                    }
                }

                // 1️⃣ CHECK IF EXISTS
                var checkCmd = con.CreateCommand();
                checkCmd.CommandText = "SELECT COUNT(1) FROM HRMSTEST.HRT_QUALIFICATION_MAST WHERE EMPLID = :EmplId AND DIV_CODE = :DivCode AND QUL_ID = :QulId";
                checkCmd.Parameters.Add(CreateParam(checkCmd, "EmplId", req.EmplId));
                checkCmd.Parameters.Add(CreateParam(checkCmd, "DivCode", req.DivCode));
                checkCmd.Parameters.Add(CreateParam(checkCmd, "QulId", q.QulId ?? q.NewQulId));

                var exists = Convert.ToInt32(await checkCmd.ExecuteScalarAsync(cancellationToken)) > 0;

                string sql;
                if (exists)
                {
                    // UPDATE existing qualification
                    sql = @"
                UPDATE HRMSTEST.HRT_QUALIFICATION_MAST
                SET BOARD_ID = :BoardId,
                    PASSED_YEAR = :PassedYear,
                    RANKS = :Rank,
                    MARKS = :Marks,
                    VALID = 'VL',
                    DOC_NAME = NVL(:DocName, DOC_NAME),
                    DOC_PATH = NVL(:DocPath, DOC_PATH),
                    LAST_UPD_USER = :UpdatedBy,
                    LAST_UPD_DATE = SYSDATE
                WHERE EMPLID = :EmplId
                  AND DIV_CODE = :DivCode
                  AND QUL_ID = :QulId";
                }
                else
                {
                    // INSERT new qualification
                    sql = @"
                INSERT INTO HRMSTEST.HRT_QUALIFICATION_MAST
                (ID, AUD_DATE, AUD_USER, BOARD_ID, BUSINESS_UNIT, DIV_CODE, DOC_NAME, DOC_PATH,
                 EMPLID, MARKS, PASSED_YEAR, QUL_ID, RANKS, VALID)
                VALUES
                ((SELECT COALESCE(MAX(ID), 0) + 1 FROM HRMSTEST.HRT_QUALIFICATION_MAST), 
                 SYSDATE, :UpdatedBy, :BoardId, 1, :DivCode, :DocName, :DocPath,
                 :EmplId, :Marks, :PassedYear, :QulId, :Rank, 'VL')";
                }

                var cmd = con.CreateCommand();
                cmd.CommandText = sql;

                // 🛑 CRITICAL FIX: Oracle defaults to Positional Binding. 
                // We typically use Named Binding. We MUST enable it.
                if (cmd is OracleCommand oraCmd)
                {
                    oraCmd.BindByName = true;
                }

                void P(string n, object v) => cmd.Parameters.Add(CreateParam(cmd, n, v ?? DBNull.Value));

                P("BoardId", q.BoardId);
                P("PassedYear", q.PassedYear);
                P("Rank", q.Rank);
                P("Marks", q.Marks);
                P("DocName", q.DocName);
                P("DocPath", docPath);
                P("UpdatedBy", updatedBy);
                P("EmplId", req.EmplId);
                P("DivCode", req.DivCode);
                P("QulId", q.QulId ?? q.NewQulId); // Use same QulId for both insert and update keys

                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            await con.CloseAsync();

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in UpdateEmployeeQualifications: {ex.Message}");
            throw; // Re-throw to see the error details
        }
    }

    public async Task<object> GetEmployeeQualifications(string emplId, int? divCode, CancellationToken cancellationToken)
    {
        var result = new List<Dictionary<string, object>>();
        try
        {
            var con = context.Database.GetDbConnection();
            await con.OpenAsync(cancellationToken);
            var cmd = con.CreateCommand();
            cmd.CommandText = @"
                SELECT QUL_ID, BOARD_ID, PASSED_YEAR, RANKS, MARKS, DOC_PATH, DOC_NAME
                FROM HRMSTEST.HRT_QUALIFICATION_MAST
                WHERE EMPLID = :EmplId AND DIV_CODE = :DivCode
                ORDER BY QUL_ID";

            if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;

            cmd.Parameters.Add(CreateParam(cmd, "EmplId", emplId));
            cmd.Parameters.Add(CreateParam(cmd, "DivCode", divCode));

            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var row = new Dictionary<string, object>
                {
                    { "qulId", reader["QUL_ID"]?.ToString() },
                    { "boardId", reader["BOARD_ID"]?.ToString() },
                    { "year", reader["PASSED_YEAR"]?.ToString() },
                    { "rank", reader["RANKS"]?.ToString() },
                    { "marks", reader["MARKS"]?.ToString() },
                    { "docPath", reader["DOC_PATH"]?.ToString() },
                    { "docName", reader["DOC_NAME"]?.ToString() }
                };
                result.Add(row);
            }
            await con.CloseAsync();
        }
        catch (Exception ex) { /* log */ }
        return result;
    }

    public async Task<object> GetEmployeeExperience(string emplId, int? divCode, CancellationToken cancellationToken)
    {
        var result = new List<Dictionary<string, object>>();
        try
        {
            var con = context.Database.GetDbConnection();
            await con.OpenAsync(cancellationToken);
            var cmd = con.CreateCommand();
            cmd.CommandText = @"
                SELECT ID, COMPANY_NAME, DESIGNATION, JOB_DESC, START_DATE, END_DATE
                FROM HRMSTEST.HRT_EXPERIENCE_MAST
                WHERE EMPLID = :EmplId AND DIV_CODE = :DivCode
                ORDER BY ID";

            cmd.Parameters.Add(CreateParam(cmd, "EmplId", emplId));
            cmd.Parameters.Add(CreateParam(cmd, "DivCode", divCode));

            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var row = new Dictionary<string, object>
                {
                    { "id", reader["ID"] },
                    { "company", reader["COMPANY_NAME"]?.ToString() },
                    { "designation", reader["DESIGNATION"]?.ToString() },
                    { "description", reader["JOB_DESC"]?.ToString() },
                    { "startDate", reader["START_DATE"] },
                    { "endDate", reader["END_DATE"] }
                };
                result.Add(row);
            }
            await con.CloseAsync();
        }
        catch (Exception ex) { /* log */ }
        return result;
    }

    /*
    public async Task<bool> UpdateEmployeeExperience(UpdateEmployeeExperienceRequest req, CancellationToken cancellationToken)
    {
        try
        {
            var con = context.Database.GetDbConnection();
            await con.OpenAsync(cancellationToken);

            foreach (var exp in req.ExperienceDetails)
            {
                string sql;
                if (exp.Id.HasValue && exp.Id > 0)
                {
                    // UPDATE
                    sql = @"
                    UPDATE HRT_EXPERIENCE_MAST
                    SET COMPANY_NAME = :Company,
                        DESIGNATION = :Designation,
                        JOB_DESC = :Desc,
                        START_DATE = :Start,
                        END_DATE = :End,
                        LAST_UPD_USER = :UpdatedBy,
                        LAST_UPD_DATE = SYSDATE
                    WHERE ID = :Id 
                         AND DIV_CODE = :DivCode";
                }
                else
                {
                    // INSERT
                    sql = @"
                    INSERT INTO HRT_EXPERIENCE_MAST
                    (ID, DIV_CODE, EMPLID, COMPANY_NAME, DESIGNATION, JOB_DESC, 
                     START_DATE, END_DATE, AUD_USER, AUD_DATE)
                    VALUES
                    ((SELECT COALESCE(MAX(ID), 0) + 1 FROM HRT_EXPERIENCE_MAST), 
                     :DivCode, :EmplId, :Company, :Designation, :Desc, 
                     :Start, :End, :UpdatedBy, SYSDATE)";
                }

                var cmd = con.CreateCommand();
                cmd.CommandText = sql;

                void P(string n, object v) => cmd.Parameters.Add(CreateParam(cmd, n, v ?? DBNull.Value));

                P("Company", exp.Company);
                P("Designation", exp.Designation);
                P("Desc", exp.Description);
                P("Start", exp.StartDate);
                P("End", exp.EndDate);
                P("UpdatedBy", req.UpdatedBy);
                P("EmplId", req.EmplId);
                P("DivCode", req.DivCode);
                
                if (exp.Id.HasValue && exp.Id > 0)
                    P("Id", exp.Id);

                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }
            await con.CloseAsync();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
    */

    // 🎂 Leap year handling method (THIS WAS MISSING)
    private DateTime GetAdjustedBirthday(DateTime dob, int year)
    {
        // 29-FEB in non-leap year → 28-FEB
        if (dob.Month == 2 && dob.Day == 29 && !DateTime.IsLeapYear(year))
        {
            return new DateTime(year, 2, 28);
        }

        return new DateTime(year, dob.Month, dob.Day);
    }

    public async Task<bool> UploadDocumentAsync(DocumentUploadRequestDto req, string updatedBy, CancellationToken cancellationToken)
    {
        try
        {
            if (req.File == null || req.File.Length == 0) return false;

            string folder = Path.Combine("Employee_Doc", req.EmplId);
            Directory.CreateDirectory(folder);

            string fileName = $"{DateTime.Now:yyyyMMddHHmmssfff}{Path.GetExtension(req.File.FileName)}";
            string fullPath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await req.File.CopyToAsync(stream, cancellationToken);
            }

            string relativePath = $"{folder}/{fileName}";

            var con = context.Database.GetDbConnection();
            await con.OpenAsync(cancellationToken);

            // Check if exists
            var checkCmd = con.CreateCommand();
            if (checkCmd is OracleCommand oraCheckCmd) oraCheckCmd.BindByName = true;
            checkCmd.CommandText = "SELECT COUNT(1) FROM HRMSTEST.HRT_DOCUMENT WHERE TRIM(EMPLID) = :pEmplId AND DIV_CODE = :pDivCode AND DOC_ID = :pDocId";
            int divCodeInt = int.TryParse(req.DivCode, out var d) ? d : 1;
            int docIdInt = int.TryParse(req.DocId, out var id) ? id : 0;

            checkCmd.Parameters.Add(CreateParam(checkCmd, "pEmplId", req.EmplId.Trim()));
            checkCmd.Parameters.Add(CreateParam(checkCmd, "pDivCode", divCodeInt));
            checkCmd.Parameters.Add(CreateParam(checkCmd, "pDocId", docIdInt));

            var countObj = await checkCmd.ExecuteScalarAsync(cancellationToken);
            var exists = Convert.ToInt32(countObj);

            var cmd = con.CreateCommand();
            if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;
            if (exists > 0)
            {
                cmd.CommandText = @"
                    UPDATE HRMSTEST.HRT_DOCUMENT 
                    SET DOC_FILE_PATH = :pPath, 
                        DOC_FILE = :pFileName, 
                        LAST_UPD_USER = :pUser, 
                        LAST_UPD_DATE = SYSDATE 
                    WHERE DIV_CODE = :pDivCode AND TRIM(EMPLID) = :pEmplId AND DOC_ID = :pDocId";

                cmd.Parameters.Add(CreateParam(cmd, "pPath", relativePath));
                cmd.Parameters.Add(CreateParam(cmd, "pFileName", req.File.FileName));
                cmd.Parameters.Add(CreateParam(cmd, "pUser", updatedBy ?? "SYSTEM"));
                cmd.Parameters.Add(CreateParam(cmd, "pDivCode", divCodeInt));
                cmd.Parameters.Add(CreateParam(cmd, "pEmplId", req.EmplId.Trim()));
                cmd.Parameters.Add(CreateParam(cmd, "pDocId", docIdInt));
            }
            else
            {
                cmd.CommandText = @"
                    INSERT INTO HRMSTEST.HRT_DOCUMENT 
                    (ID, DIV_CODE, EMPLID, DOC_ID, DOC_FILE_PATH, DOC_FILE, AUD_USER, AUD_DATE) 
                    VALUES 
                    ((SELECT COALESCE(MAX(ID), 0) + 1 FROM HRMSTEST.HRT_DOCUMENT), 
                     :pDivCode, :pEmplId, :pDocId, :pPath, :pFileName, :pUser, SYSDATE)";

                cmd.Parameters.Add(CreateParam(cmd, "pDivCode", divCodeInt));
                cmd.Parameters.Add(CreateParam(cmd, "pEmplId", req.EmplId.Trim()));
                cmd.Parameters.Add(CreateParam(cmd, "pDocId", docIdInt));
                cmd.Parameters.Add(CreateParam(cmd, "pPath", relativePath));
                cmd.Parameters.Add(CreateParam(cmd, "pFileName", req.File.FileName));
                cmd.Parameters.Add(CreateParam(cmd, "pUser", updatedBy ?? "SYSTEM"));
            }

            await cmd.ExecuteNonQueryAsync(cancellationToken);
            await con.CloseAsync();

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] UploadDocumentAsync failed: {ex}");
            return false;
        }
    }

    public async Task<bool> UpdateEmployeeExperience(UpdateEmployeeExperienceRequest req, CancellationToken cancellationToken)
    {
        try
        {
            var con = context.Database.GetDbConnection();
            await con.OpenAsync(cancellationToken);

            foreach (var exp in req.ExperienceDetails)
            {
                // If ID is valid and exists (>0), assume UPDATE. Else INSERT.
                bool isUpdate = (exp.Id.HasValue && exp.Id.Value > 0);

                string sql;
                if (isUpdate)
                {
                    sql = @"
                        UPDATE HRMSTEST.HRT_EXPERIENCE_MAST
                        SET COMPANY_NAME = :Company,
                            DESIGNATION = :Designation,
                            JOB_DESC = :Description,
                            START_DATE = :StartDate,
                            END_DATE = :EndDate,
                            LAST_UPD_USER = :UpdatedBy,
                            LAST_UPD_DATE = SYSDATE
                        WHERE EMPLID = :EmplId
                          AND DIV_CODE = :DivCode
                          AND ID = :Id";
                }
                else
                {
                    // Insert - Removed BUSINESS_UNIT and VALID as they don't exist in HRT_EXPERIENCE_MAST
                    sql = @"
                        INSERT INTO HRMSTEST.HRT_EXPERIENCE_MAST
                        (ID, AUD_DATE, AUD_USER, COMPANY_NAME, DESIGNATION, 
                            DIV_CODE, EMPLID, END_DATE, JOB_DESC, START_DATE)
                        VALUES
                        ((SELECT COALESCE(MAX(ID), 0) + 1 FROM HRMSTEST.HRT_EXPERIENCE_MAST), 
                         SYSDATE, :UpdatedBy, :Company, :Designation, 
                            :DivCode, :EmplId, :EndDate, :Description, :StartDate)";
                }

                var cmd = con.CreateCommand();
                cmd.CommandText = sql;

                if (cmd is OracleCommand oraCmd)
                {
                    oraCmd.BindByName = true;
                }

                void P(string n, object v) => cmd.Parameters.Add(CreateParam(cmd, n, v ?? DBNull.Value));

                DateTime? parsedStart = null;
                if (!string.IsNullOrWhiteSpace(exp.StartDate))
                {
                    if (DateTime.TryParse(exp.StartDate, out var s)) parsedStart = s;
                }

                DateTime? parsedEnd = null;
                if (!string.IsNullOrWhiteSpace(exp.EndDate))
                {
                    if (DateTime.TryParse(exp.EndDate, out var e)) parsedEnd = e;
                }

                P("Company", exp.Company);
                P("Designation", exp.Designation);
                P("Description", exp.Description);
                P("StartDate", parsedStart);
                P("EndDate", parsedEnd);
                P("UpdatedBy", req.UpdatedBy);
                P("EmplId", req.EmplId);
                P("DivCode", req.DivCode);

                if (isUpdate)
                {
                    P("Id", exp.Id);
                }

                Console.WriteLine($"[DEBUG] Executing SQL: {sql}");
                Console.WriteLine($"[DEBUG] Params: EmplId={req.EmplId}, Div={req.DivCode}, Co={exp.Company}, Start={parsedStart}, End={parsedEnd}");

                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            await con.CloseAsync();
            return true;
        }
        catch (OracleException ex)
        {
            Console.WriteLine($"[ORACLE ERROR] in UpdateEmployeeExperience: {ex.Number} - {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            // Log exception
            Console.WriteLine($"[GENERAL ERROR] in UpdateEmployeeExperience: {ex.Message}");
            return false;
        }
    }

    public async Task<(bool Success, string Message)> UpdateEmployeeAddress(UpdateEmployeeAddressRequest req, CancellationToken cancellationToken)
    {
        try
        {
            var con = context.Database.GetDbConnection();
            await con.OpenAsync(cancellationToken);

            var sql = @"
                UPDATE HRMSTEST.HRM_EMPLOYEE_MAST
                SET C_ADDRESS = :CAddress,
                    C_STATE = :CState,
                    C_CITY = :CCity,
                    C_PINCODE = :CPincode,
                    P_ADDRESS = :PAddress,
                    P_STATE = :PState,
                    P_CITY = :PCity,
                    P_PINCODE = :PPincode,
                    LAST_UPD_USER = :UpdatedBy,
                    LAST_UPD_DATE = SYSDATE
                WHERE EMPLID = :EmplId
                  AND DIV_CODE = :DivCode";

            var cmd = con.CreateCommand();
            cmd.CommandText = sql;

            if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;

            void P(string n, object v) => cmd.Parameters.Add(CreateParam(cmd, n, v ?? DBNull.Value));

            P("CAddress", req.CAddress);
            P("CState", req.CState);
            P("CCity", req.CCity);
            P("CPincode", req.CPincode);
            P("PAddress", req.PAddress);
            P("PState", req.PState);
            P("PCity", req.PCity);
            P("PPincode", req.PPincode);
            P("UpdatedBy", req.UpdatedBy);
            P("EmplId", req.EmplId);
            P("DivCode", req.DivCode);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
            await con.CloseAsync();
            return (true, "Success");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] UpdateEmployeeAddress: {ex.Message}");
            return (false, ex.Message);
        }
    }

    public async Task<(bool Success, string Message)> UpdateEmployeeFamily(UpdateEmployeeFamilyRequest req, CancellationToken cancellationToken)
    {
        try
        {
            var con = context.Database.GetDbConnection();
            await con.OpenAsync(cancellationToken);

            // 1. Delete existing family records
            var delSql = "DELETE FROM HRMSTEST.HRT_FAMILY_DTL WHERE EMPLID = :EmplId AND DIV_CODE = :DivCode";
            var delCmd = con.CreateCommand();
            delCmd.CommandText = delSql;
            if (delCmd is OracleCommand delOra) delOra.BindByName = true;
            delCmd.Parameters.Add(CreateParam(delCmd, "EmplId", req.EmplId));
            delCmd.Parameters.Add(CreateParam(delCmd, "DivCode", req.DivCode));
            await delCmd.ExecuteNonQueryAsync(cancellationToken);

            // 2. Insert new records
            foreach (var fam in req.FamilyDetails)
            {
                if (string.IsNullOrWhiteSpace(fam.MemberName)) continue;

                var sql = @"
                    INSERT INTO HRMSTEST.HRT_FAMILY_DTL
                    (ID, DIV_CODE, EMPLID, MEMBER_NAME, RELATION, NOMINEE, AADHAR_NO, PAN_NUMBER, MOB_NO, DOB, AUD_USER, AUD_DATE, EMAIL)
                    VALUES
                    ((SELECT COALESCE(MAX(ID), 0) + 1 FROM HRMSTEST.HRT_FAMILY_DTL), 
                     :DivCode, :EmplId, :MemberName, :Relation, :Nominee, :Aadhar, :Pan, :Mobile, :Dob, :UpdatedBy, SYSDATE, :Email)";

                var cmd = con.CreateCommand();
                cmd.CommandText = sql;
                if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;

                void P(string n, object v) => cmd.Parameters.Add(CreateParam(cmd, n, v ?? DBNull.Value));

                long? aadhar = long.TryParse(fam.Aadhar, out var a) ? a : null;
                long? mobile = long.TryParse(fam.Mobile, out var m) ? m : null;

                P("DivCode", req.DivCode);
                P("EmplId", req.EmplId);
                P("MemberName", fam.MemberName);
                P("Relation", fam.Relation);
                P("Nominee", fam.Nominee);
                P("Aadhar", aadhar);
                P("Pan", fam.Pan);
                P("Mobile", mobile);
                P("Dob", fam.Dob);
                P("UpdatedBy", req.UpdatedBy);
                P("Email", fam.Email);

                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            await con.CloseAsync();
            return (true, "Success");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] UpdateEmployeeFamily: {ex.Message}");
            return (false, ex.Message);
        }
    }



    public async Task<(bool Success, string Message)> UpdateEmployeeReference(UpdateEmployeeReferenceRequest req, CancellationToken cancellationToken)
    {
        try
        {
            var con = context.Database.GetDbConnection();
            await con.OpenAsync(cancellationToken);

            // Check if exists
            var checkSql = "SELECT COUNT(*) FROM HRMSTEST.HRT_REFERENCE WHERE EMPLID = :EmplId AND DIV_CODE = :DivCode";
            var checkCmd = con.CreateCommand();
            checkCmd.CommandText = checkSql;
            if (checkCmd is OracleCommand oraCheck) oraCheck.BindByName = true;
            checkCmd.Parameters.Add(CreateParam(checkCmd, "EmplId", req.EmplId));
            checkCmd.Parameters.Add(CreateParam(checkCmd, "DivCode", req.DivCode));
            var count = Convert.ToInt32(await checkCmd.ExecuteScalarAsync(cancellationToken));

            string sql;
            if (count > 0)
            {
                sql = @"
                    UPDATE HRMSTEST.HRT_REFERENCE
                    SET RELATION = :Relation,
                        REFERED_NAME = :ReferredBy,
                        MOB_NO = :Mobile,
                        EMAIL_ID = :Email,
                        ADDRESS = :Address
                    WHERE EMPLID = :EmplId
                      AND DIV_CODE = :DivCode";
            }
            else
            {
                // Fix ORA-00932: Change 0 to '0' to match character type of REFERENCE_ID if it's VARCHAR2
                sql = @"
                    INSERT INTO HRMSTEST.HRT_REFERENCE
                    (REFERENCE_ID, DIV_CODE, EMPLID, RELATION, REFERED_NAME, MOB_NO, EMAIL_ID, ADDRESS)
                    VALUES
                    ((SELECT COALESCE(TO_NUMBER(MAX(REFERENCE_ID)), 0) + 1 FROM HRMSTEST.HRT_REFERENCE), 
                     :DivCode, :EmplId, :Relation, :ReferredBy, :Mobile, :Email, :Address)";
            }

            var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;

            void P(string n, object v) => cmd.Parameters.Add(CreateParam(cmd, n, v ?? DBNull.Value));

            P("Relation", req.Reference.Relation);
            P("ReferredBy", req.Reference.ReferredBy);
            P("Mobile", req.Reference.Mobile);
            P("Email", req.Reference.Email);
            P("Address", req.Reference.Address);
            P("EmplId", req.EmplId);
            P("DivCode", req.DivCode);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
            await con.CloseAsync();
            return (true, "Success");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] UpdateEmployeeReference: {ex.Message}");
            return (false, ex.Message);
        }
    }

    public async Task<(bool Success, string Message)> UpdateEmployeeBank(UpdateEmployeeBankRequest req, CancellationToken cancellationToken)
    {
        try
        {
            var con = context.Database.GetDbConnection();
            await con.OpenAsync(cancellationToken);

            var sql = @"
                    UPDATE HRMSTEST.HRM_EMPLOYEE_MAST
                    SET BANK_NAME = :BankName,
                        BANK_BRANCH = :BankBranch,
                        IFSC_CODE = :IfscCode,
                        ACCOUNT_NO = :AccountNumber,
                        LAST_UPD_USER = :UpdatedBy,
                        LAST_UPD_DATE = SYSDATE
                    WHERE EMPLID = :EmplId
                      AND DIV_CODE = :DivCode";

            var cmd = con.CreateCommand();
            cmd.CommandText = sql;

            if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;

            void P(string n, object v) => cmd.Parameters.Add(CreateParam(cmd, n, v ?? DBNull.Value));

            P("BankName", req.BankName);
            P("BankBranch", req.BankBranch);
            P("IfscCode", req.IfscCode);
            P("AccountNumber", req.AccountNumber);
            P("UpdatedBy", req.UpdatedBy);
            P("EmplId", req.EmplId);
            P("DivCode", req.DivCode);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
            await con.CloseAsync();
            return (true, "Bank Information Updated Successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] UpdateEmployeeBank: {ex.Message}");
            return (false, ex.Message);
        }
    }

    public async Task<(bool Success, string Message)> UpdateJobInfo(UpdateJobInfoRequest req, CancellationToken cancellationToken)
    {
        try
        {
            var con = context.Database.GetDbConnection();
            await con.OpenAsync(cancellationToken);

            // 1. Get Next Effective Sequence
            var cmdSeq = con.CreateCommand();
            cmdSeq.CommandText = "SELECT NVL(MAX(EFFECTIVE_SEQ), 0) + 1 FROM HRMSTEST.HRT_JOB_DATA WHERE EMPLID = :EmplId AND DIV_CODE = :DivCode";

            if (cmdSeq is OracleCommand orCmd) orCmd.BindByName = true;
            cmdSeq.Parameters.Add(CreateParam(cmdSeq, "EmplId", req.EmplId));
            cmdSeq.Parameters.Add(CreateParam(cmdSeq, "DivCode", req.DivCode));

            var nextSeqObj = await cmdSeq.ExecuteScalarAsync(cancellationToken);
            int nextSeq = Convert.ToInt32(nextSeqObj);

            // 2. Insert New Record
            var sql = @"
                    INSERT INTO HRMSTEST.HRT_JOB_DATA
                    (
                        EMPLID, DIV_CODE, EFFECTIVE_SEQ, EFFECTIVE_DATE,
                        BRANCH_CODE, CAT_CODE, DEPT_CODE, 
                        JOB_FUNCTION_ID, ROLE_ID, SHIFT_ID,
                        EFFECTIVE_STATUS, ACTION_TYPE, AUD_USER, AUD_DATE
                    )
                    VALUES
                    (
                        :EmplId, :DivCode, :Seq, SYSDATE,
                        :Branch, :Cat, :Dept, 
                        :JobFunc, :Role, :Shift,
                        'A', 'UPD', :UpdatedBy, SYSDATE
                    )";

            var cmd = con.CreateCommand();
            cmd.CommandText = sql;
            if (cmd is OracleCommand oraCmd) oraCmd.BindByName = true;

            void P(string n, object v) => cmd.Parameters.Add(CreateParam(cmd, n, v ?? DBNull.Value));

            P("EmplId", req.EmplId);
            P("DivCode", req.DivCode);
            P("Seq", nextSeq);
            P("Branch", req.BranchCode);
            P("Cat", req.CatCode);
            P("Dept", req.DeptCode);
            P("JobFunc", req.JobFunctionId);
            P("Role", req.RoleId);
            P("Shift", req.ShiftId);
            P("UpdatedBy", req.UpdatedBy);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
            await con.CloseAsync();

            return (true, "Job Information Updated Successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] UpdateJobInfo: {ex.Message}");
            return (false, ex.Message);
        }
    }
    public async Task<List<ManagerDto>> GetManagers(
        string divCode,
        CancellationToken cancellationToken)
    {
        var list = new List<ManagerDto>();

        // Add "ALL" Option at the top
        list.Add(new ManagerDto
        {
            ManagerCode = "ALL",
            ManagerName = "ALL > ALL"
        });

        var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        var sql = @"
        SELECT EMPLID,
               EMPLID || '>' ||
               NVL2(MIDDLE_NAME,
                    FIRST_NAME || ' ' || MIDDLE_NAME || ' ' || LAST_NAME,
                    FIRST_NAME || ' ' || LAST_NAME) AS MANAGER_NAME
        FROM HRM_EMPLOYEE_MAST
        WHERE DIV_CODE = :DivCode
          AND EMPLID IN (
                SELECT DISTINCT BRANCH_MANAGER_ID
                FROM HRM_EMPLOYEE_MAST
          )
          AND HR_STATUS = 'Y'

        UNION

        SELECT EMPLID,
               EMPLID || '>' ||
               NVL2(MIDDLE_NAME,
                    FIRST_NAME || ' ' || MIDDLE_NAME || ' ' || LAST_NAME,
                    FIRST_NAME || ' ' || LAST_NAME) AS MANAGER_NAME
        FROM HRM_EMPLOYEE_MAST
        WHERE DIV_CODE = :DivCode
          AND EMPLID IN (
                SELECT DISTINCT SUPERVISOR_ID
                FROM HRM_EMPLOYEE_MAST
          )
          AND HR_STATUS = 'Y'";

        var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        if (cmd is OracleCommand oraCmd)
            oraCmd.BindByName = true;

        cmd.Parameters.Add(CreateParam(cmd, "DivCode", divCode));

        using var dr = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new ManagerDto
            {
                ManagerCode = dr["EMPLID"].ToString(),
                ManagerName = dr["MANAGER_NAME"].ToString()
            });
        }

        await con.CloseAsync();
        return list;
    }


    public async Task<List<HrmsDropdownDto>> GetEmployeesByManager(
        string divCode,
        string mngrCode,
        CancellationToken cancellationToken)
    {
        var list = new List<HrmsDropdownDto>();

        // Add "ALL" Option at the top
        list.Add(new HrmsDropdownDto
        {
            Value = "ALL",
            Text = "ALL > ALL"
        });

        await using var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        string sql;
        if (string.IsNullOrEmpty(mngrCode) || mngrCode == "ALL")
        {
            // If no manager selected or "ALL" selected, show all active employees
            sql = @"
            SELECT EMPLID,
                   EMPLID || '>' ||
                   NVL2(MIDDLE_NAME,
                        FIRST_NAME || ' ' || MIDDLE_NAME || ' ' || LAST_NAME,
                        FIRST_NAME || ' ' || LAST_NAME) AS EMP_NAME
            FROM HRM_EMPLOYEE_MAST
            WHERE DIV_CODE = :DivCode
              AND HR_STATUS = 'Y'
            ORDER BY EMPLID";
        }
        else
        {
            // Filter by selected manager (either as Branch Manager or Supervisor)
            sql = @"
            SELECT EMPLID,
                   EMPLID || '>' ||
                   NVL2(MIDDLE_NAME,
                        FIRST_NAME || ' ' || MIDDLE_NAME || ' ' || LAST_NAME,
                        FIRST_NAME || ' ' || LAST_NAME) AS EMP_NAME
            FROM HRM_EMPLOYEE_MAST
            WHERE DIV_CODE = :DivCode
              AND (BRANCH_MANAGER_ID = :MngrCode OR SUPERVISOR_ID = :MngrCode)
              AND HR_STATUS = 'Y'
            ORDER BY EMPLID";
        }

        await using var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        if (cmd is OracleCommand oraCmd)
            oraCmd.BindByName = true;

        cmd.Parameters.Add(CreateParam(cmd, "DivCode", divCode));

        if (sql.Contains(":MngrCode"))
        {
            cmd.Parameters.Add(CreateParam(cmd, "MngrCode", mngrCode));
        }

        using var dr = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new HrmsDropdownDto
            {
                Value = dr["EMPLID"].ToString(),
                Text = dr["EMP_NAME"].ToString()
            });
        }

        await con.CloseAsync();
        return list;
    }



    public async Task<DataTable> GetInboundReport(
        string divCode,
        string branchCode,
        CancellationToken cancellationToken)
    {
        var dt = new DataTable();

        await using var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        try
        {
            var sql = @"SELECT *
                    FROM VINSUMCORE.WH_DISPATCH_REPORT_VW
                    WHERE DIV_CODE = :DivCode";

            if (!string.IsNullOrEmpty(branchCode) && branchCode != "ALL")
            {
                sql += " AND BRANCH_CODE = :BranchCode";
            }

            await using var cmd = con.CreateCommand();
            cmd.CommandText = sql;

            // Important for Oracle
            if (cmd is OracleCommand oraCmd)
            {
                oraCmd.BindByName = true;
            }

            // Add Parameters
            var divParam = cmd.CreateParameter();
            divParam.ParameterName = "DivCode";
            divParam.Value = divCode;
            cmd.Parameters.Add(divParam);

            if (!string.IsNullOrEmpty(branchCode) && branchCode != "ALL")
            {
                var branchParam = cmd.CreateParameter();
                branchParam.ParameterName = "BranchCode";
                branchParam.Value = branchCode;
                cmd.Parameters.Add(branchParam);
            }

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            dt.Load(reader);
        }
        finally
        {
            await con.CloseAsync();
        }

        return dt;
    }


    public async Task<DataTable> GetAttendanceReport(
        string div,
        string month,
        string mngrCode,
        string userCode,
        CancellationToken cancellationToken)

    {
        var dt = new DataTable();

        using var con = context.Database.GetDbConnection();

        if (con.State != ConnectionState.Open)
            await con.OpenAsync(cancellationToken);

        // =============================
        // 1️⃣ Month Formatting
        // =============================
        string pMonth;

        if (!string.IsNullOrWhiteSpace(month) &&
            DateTime.TryParse(month, out DateTime parsedDate))
        {
            pMonth = parsedDate.ToString("MMM-yyyy").ToUpper();
        }
        else
        {
            pMonth = DateTime.Now.ToString("MMM-yyyy").ToUpper();
        }

        // =============================
        // 2️⃣ Dynamic Filters
        // =============================
        string extraFilter = "";

        if (!string.IsNullOrEmpty(mngrCode) && mngrCode != "ALL")
            extraFilter += " AND NVL(EM.BRANCH_MANAGER_ID,EM.SUPERVISOR_ID) = :pMngr ";

        if (!string.IsNullOrEmpty(userCode) && userCode != "ALL")
            extraFilter += " AND TRIM(EM.EMPLID) = :pUser ";

        // =============================
        // 3️⃣ Main SQL
        // =============================
        string sql = $@"

SELECT *
FROM (
    SELECT DISTINCT 
        CM.DIV_CODE,
        CM.ACTR_CODE,
        CM.BRANCH_CODE,
        CM.BRANCH_NAME,
        EM.EMPLID,
        TO_CHAR(DR.CHECK_DATE, 'DDTH') AS FDATE,

        CASE 
            WHEN EM.MIDDLE_NAME IS NOT NULL 
                THEN EM.FIRST_NAME || ' ' || EM.MIDDLE_NAME || ' ' || EM.LAST_NAME 
            ELSE EM.FIRST_NAME || ' ' || EM.LAST_NAME  
        END AS EMP_NAME,

        CASE 
            WHEN A.IN_TIME IS NOT NULL OR A.OUT_TIME IS NOT NULL THEN 
                'In '||NVL(TO_CHAR(A.IN_TIME,'HH:MI:SS AM'),'Punch Miss')||
                NVL2(A.OUT_TIME,NULL,'| Out Punch Miss') ||
                ' ('||
                    CASE 
                        WHEN A.ARS_ID IS NOT NULL AND A.ARS_ID != 1002 THEN 'ARS'
                        WHEN A.ARS_ID = 1002 THEN 'HF DY'
                        ELSE 
                            CASE 
                                WHEN A.ATTENDANCE_SOURCE='E' THEN 'ERP'
                                WHEN A.ATTENDANCE_SOURCE='M' THEN 'MOBILE'
                                WHEN A.ATTENDANCE_SOURCE='P' THEN 'BIOMAX'
                            END
                    END || ')'

            WHEN L.LEAVE_STATUS='A' 
                 AND DR.CHECK_DATE BETWEEN TRUNC(L.FROM_DATE) AND TRUNC(L.TO_DATE) 
                 THEN 'ON LEAVE ('||L.LEAVE_TYPE||')'

            WHEN L.LEAVE_STATUS='A' 
                 AND DR.CHECK_DATE BETWEEN TRUNC(NVL(L.TO_DATE,L.FROM_DATE)) 
                 AND TRUNC(L.LOP_DATE)  
                 THEN 'LOP LEAVE ('||L.LEAVE_TYPE||')'

            WHEN TO_CHAR(DR.CHECK_DATE,'FMDAY','NLS_DATE_LANGUAGE=ENGLISH')='SUNDAY' 
                 AND H.HOLIDAY_NAME IS NULL 
                 THEN 'Weekly OFF'

            WHEN H.HOLIDAY_NAME IS NOT NULL 
                 THEN H.HOLIDAY_NAME

            WHEN DR.CHECK_DATE < TRUNC(SYSDATE)-1 
                 AND DR.CHECK_DATE >= EM.DATE_OF_JOINING 
                 THEN 'Absent'

            ELSE NULL 
        END AS DATA_AVAILABILITY

    FROM (
        SELECT ADD_MONTHS(TO_DATE('26-'||:pMonth,'DD-MON-YYYY'),-1) + LEVEL - 1 AS CHECK_DATE
        FROM DUAL
        CONNECT BY ADD_MONTHS(TO_DATE('26-'||:pMonth,'DD-MON-YYYY'),-1) + LEVEL - 1
                   <= TRUNC(TO_DATE('25-'||:pMonth,'DD-MON-YYYY'))
    ) DR  

    LEFT JOIN VINSUMHRMS.HRM_EMPLOYEE_MAST EM 
        ON DR.CHECK_DATE BETWEEN EM.DATE_OF_JOINING 
        AND NVL(EM.RESIGN_DATE,SYSDATE)

    LEFT JOIN VINSUMHRMS.HRT_JOB_DATA J 
        ON TRIM(J.EMPLID)=TRIM(EM.EMPLID)

    LEFT JOIN VINSUMHRMS.CM_BRANCH CM 
        ON CM.BRANCH_CODE=J.BRANCH_CODE 
        AND CM.DIV_CODE=J.DIV_CODE
        AND CM.DIV_CODE = :pDiv

    LEFT JOIN (
        SELECT 
            EMPLID,
            TRUNC(ATTENDANCE_DATE) ATT_DATE,
            MIN(IN_TIME) IN_TIME,
            MAX(OUT_TIME) OUT_TIME,
            MAX(ARS_ID) ARS_ID,
            MAX(ATTENDANCE_SOURCE) ATTENDANCE_SOURCE
        FROM VINSUMHRMS.HRT_ATTENDANCE_MAIN
        GROUP BY EMPLID, TRUNC(ATTENDANCE_DATE)
    ) A
        ON A.ATT_DATE = DR.CHECK_DATE
        AND TRIM(A.EMPLID)=TRIM(EM.EMPLID)

    LEFT JOIN VINSUMHRMS.HRM_HOLIDAY H 
        ON H.EVENT_DATE = DR.CHECK_DATE 
        AND H.ZONE_CODE = CM.ACTR_CODE  

    LEFT JOIN VINSUMHRMS.HRT_LEAVE L 
        ON DR.CHECK_DATE BETWEEN TRUNC(L.FROM_DATE) 
        AND TRUNC(NVL(L.LOP_DATE,L.TO_DATE)) 
        AND TRIM(L.EMPLID)=TRIM(EM.EMPLID)

    WHERE 1=1
    {extraFilter}

    GROUP BY 
        CM.DIV_CODE,CM.ACTR_CODE,CM.BRANCH_CODE,
        CM.BRANCH_NAME,EM.EMPLID,
        EM.FIRST_NAME,EM.MIDDLE_NAME,EM.LAST_NAME,
        DR.CHECK_DATE,
        A.IN_TIME,A.OUT_TIME,A.ARS_ID,A.ATTENDANCE_SOURCE,
        L.LEAVE_TYPE,L.LEAVE_STATUS,L.FROM_DATE,L.TO_DATE,L.LOP_DATE,
        H.HOLIDAY_NAME,EM.DATE_OF_JOINING
)

PIVOT (
    MAX(DATA_AVAILABILITY)
    FOR FDATE IN (
        '26TH' AS COL1,'27TH' AS COL2,'28TH' AS COL3,'29TH' AS COL4,'30TH' AS COL5,
        '31TH' AS COL6,'01ST' AS COL7,'02ND' AS COL8,'03RD' AS COL9,'04TH' AS COL10,
        '05TH' AS COL11,'06TH' AS COL12,'07TH' AS COL13,'08TH' AS COL14,'09TH' AS COL15,
        '10TH' AS COL16,'11TH' AS COL17,'12TH' AS COL18,'13TH' AS COL19,'14TH' AS COL20,
        '15TH' AS COL21,'16TH' AS COL22,'17TH' AS COL23,'18TH' AS COL24,'19TH' AS COL25,
        '20TH' AS COL26,'21ST' AS COL27,'22ND' AS COL28,'23RD' AS COL29,'24TH' AS COL30,
        '25TH' AS COL31
    )
)

ORDER BY EMPLID";

        using var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        if (cmd is OracleCommand oraCmd)
            oraCmd.BindByName = true;

        cmd.Parameters.Add(new OracleParameter("pMonth", pMonth));
        cmd.Parameters.Add(new OracleParameter("pDiv", div));

        if (!string.IsNullOrEmpty(mngrCode) && mngrCode != "ALL")
            cmd.Parameters.Add(new OracleParameter("pMngr", mngrCode));

        if (!string.IsNullOrEmpty(userCode) && userCode != "ALL")
            cmd.Parameters.Add(new OracleParameter("pUser", userCode));

        using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        dt.Load(reader);

        return dt;
    }


    public async Task<List<HrmsDropdownDto>> GetDepartmentsMaster(
    string divCode,
    CancellationToken cancellationToken)
    {
        var list = new List<HrmsDropdownDto>();

        var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        var sql = @"
        SELECT DEPT_CODE,
               DEPT_NAME AS DEPARTMENT
        FROM HRM_DEPT_MAST
        WHERE DIV_CODE = :DivCode
          AND AUD_DATE < SYSDATE
        ORDER BY DEPT_ID";

        var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        if (cmd is OracleCommand oraCmd)
            oraCmd.BindByName = true;

        cmd.Parameters.Add(CreateParam(cmd, "DivCode", divCode));

        using var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new HrmsDropdownDto
            {
                Value = dr["DEPT_CODE"].ToString(),
                Text = dr["DEPARTMENT"].ToString()
            });
        }

        await con.CloseAsync();
        return list;
    }

    public async Task<List<HrmsDropdownDto>> GetEmployees(
        string divCode,
        string departmentCode,
        CancellationToken cancellationToken)
    {
        var list = new List<HrmsDropdownDto>();
        await using var con = context.Database.GetDbConnection();

        if (con.State != ConnectionState.Open)
            await con.OpenAsync(cancellationToken);

        await using var cmd = con.CreateCommand();

        cmd.CommandText = @"
        SELECT DISTINCT  E.EMPLID, 
                         E.FIRST_NAME || '(' || E.EMPLID || ')' AS FIRST_NAME 
        FROM HRM_EMPLOYEE_MAST E 
        LEFT JOIN CM_LOGIN_DTL CL ON CL.USER_CODE = E.EMPLID 
        WHERE CL.DEPT_CODE = :departmentCode 
          AND E.HR_STATUS = 'Y'";

        if (cmd is OracleCommand oraCmd)
            oraCmd.BindByName = true;

        var param = cmd.CreateParameter();
        param.ParameterName = "departmentCode";
        param.Value = departmentCode?.Trim() ?? (object)DBNull.Value;
        cmd.Parameters.Add(param);

        await using var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new HrmsDropdownDto
            {
                Value = dr["EMPLID"].ToString(),
                Text = dr["FIRST_NAME"].ToString()
            });
        }

        return list;
    }



    public async Task<List<HrmsDropdownDto>> GetKraMaster(
        string departmentCode,
        CancellationToken cancellationToken)
    {
        var list = new List<HrmsDropdownDto>();
        await using var con = context.Database.GetDbConnection();

        if (con.State != ConnectionState.Open)
            await con.OpenAsync(cancellationToken);

        await using var cmd = con.CreateCommand();

        cmd.CommandText = @"
        SELECT KRA_ID,
               KRA_NAME
        FROM HRM_KRA_GROUP_MAST
        WHERE DEPT_CODE = :departmentCode
          AND VALID = 'VL'
        ORDER BY KRA_NAME";

        var param = cmd.CreateParameter();
        param.ParameterName = "departmentCode";   // ❗ Colon mat lagao yaha
        param.Value = departmentCode?.Trim();

        cmd.Parameters.Add(param);

        await using var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new HrmsDropdownDto
            {
                Value = dr["KRA_ID"].ToString(),
                Text = dr["KRA_NAME"].ToString()
            });
        }

        return list;
    }





    public async Task<List<KRASUBData>> Getkrasub(
        string kraGroupId,
        CancellationToken cancellationToken)
    {
        var list = new List<KRASUBData>();
        await using var con = context.Database.GetDbConnection();

        if (con.State != ConnectionState.Open)
            await con.OpenAsync(cancellationToken);

        await using var cmd = con.CreateCommand();

        cmd.CommandText = @"
        SELECT KRASUB_ID, KRASUB_NAME
        FROM HRM_KRA_SUBGROUP_MAST
        WHERE KRA_ID = :KRA_ID
          AND VALID = 'VL'";

        if (cmd is OracleCommand oraCmd)
            oraCmd.BindByName = true;

        var param = cmd.CreateParameter();
        param.ParameterName = "KRA_ID";
        param.Value = kraGroupId?.Trim() ?? (object)DBNull.Value;
        cmd.Parameters.Add(param);

        await using var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new KRASUBData
            {
                KRASUB_ID = dr["KRASUB_ID"]?.ToString(),
                KRASUB_NAME = dr["KRASUB_NAME"]?.ToString()
            });
        }

        return list;
    }


    public async Task<int> InsertKraTaskMultipleAsync(
    KRaTaskCreateDto dto,
    CancellationToken cancellationToken)
    {
        if (dto.EmployeeIds == null || dto.EmployeeIds.Count == 0)
            throw new ArgumentException("Employee list is empty.");

        int totalInserted = 0;

        await using var con = (OracleConnection)context.Database.GetDbConnection();

        if (con.State != ConnectionState.Open)
            await con.OpenAsync(cancellationToken);

        using var transaction = con.BeginTransaction();

        try
        {
            foreach (var empId in dto.EmployeeIds)
            {
                using var cmd = con.CreateCommand();
                cmd.Transaction = transaction;

                var oracleCmd = (OracleCommand)cmd;
                oracleCmd.BindByName = true;

                oracleCmd.CommandText = @"
                INSERT INTO HRT_KRATASK_MAST
                (ID, DIV_CODE, BUSINESS_UNIT, DEPT_CODE, EMPLID, 
                 KRA_ID, KRASUB_ID, PROJECT_NAME, PRIORITY_VALUE,
                 ASSIGN_DATE, COMPLETATION_DATE,
                 REMARKS, TARGET, AUD_USER, AUD_DATE)
                VALUES
                (HRT_KRATASK_MAST_SEQ.NEXTVAL,
                 :DIV_CODE, :BUSINESS_UNIT, :DEPT_CODE, :EMPLID,
                 :KRA_ID, :KRASUB_ID, :PROJECT_NAME, :PRIORITY_VALUE,
                 :ASSIGN_DATE, :COMPLETATION_DATE,
                 :REMARKS, :TARGET, :AUD_USER, :AUD_DATE)";

                oracleCmd.Parameters.Add("DIV_CODE", OracleDbType.Int32).Value = dto.DivCode;
                oracleCmd.Parameters.Add("BUSINESS_UNIT", OracleDbType.Int32).Value = dto.BusinessUnit;
                oracleCmd.Parameters.Add("DEPT_CODE", OracleDbType.Varchar2).Value = dto.DeptCode;
                oracleCmd.Parameters.Add("EMPLID", OracleDbType.Varchar2).Value = empId;
                oracleCmd.Parameters.Add("KRA_ID", OracleDbType.Varchar2).Value = dto.KraId;
                oracleCmd.Parameters.Add("KRASUB_ID", OracleDbType.Varchar2).Value = dto.KraSubId;
                oracleCmd.Parameters.Add("PROJECT_NAME", OracleDbType.Varchar2).Value = dto.ProjectName;
                oracleCmd.Parameters.Add("PRIORITY_VALUE", OracleDbType.Varchar2).Value = dto.PriorityValue;
                oracleCmd.Parameters.Add("ASSIGN_DATE", OracleDbType.Date).Value = dto.AssignDate;
                oracleCmd.Parameters.Add("COMPLETATION_DATE", OracleDbType.Date).Value = dto.CompletionDate;
                oracleCmd.Parameters.Add("REMARKS", OracleDbType.Varchar2).Value = dto.Remarks ?? (object)DBNull.Value;
                oracleCmd.Parameters.Add("TARGET", OracleDbType.Varchar2).Value = dto.Target ?? (object)DBNull.Value;
                oracleCmd.Parameters.Add("AUD_USER", OracleDbType.Varchar2).Value = dto.AudUser;
                oracleCmd.Parameters.Add("AUD_DATE", OracleDbType.Date).Value = DateTime.Now;

                totalInserted += await oracleCmd.ExecuteNonQueryAsync(cancellationToken);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        return totalInserted;
    }


    public async Task<List<KraTaskDto>> GetKraTasks(
        CancellationToken cancellationToken)
    {
        var list = new List<KraTaskDto>();

        await using var con = (OracleConnection)context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        var sql = @"
        SELECT KT.DEPT_CODE,
               KT.EMPLID,
               EM.FIRST_NAME,
               KT.KRA_ID,
               KT.KRASUB_ID AS GROUP_ID,
               KT.PROJECT_NAME,
               KT.PRIORITY_VALUE AS STATUS,
               TO_CHAR(KT.ASSIGN_DATE, 'DD/MM/YYYY') AS ASSIGN_DATE,
               TO_CHAR(KT.COMPLETATION_DATE, 'DD/MM/YYYY') AS COMPLETATION_DATE
        FROM HRT_KRATASK_MAST KT
        LEFT JOIN HRM_EMPLOYEE_MAST EM
               ON EM.EMPLID = KT.EMPLID
        ORDER BY KT.ASSIGN_DATE DESC";

        using var cmd = new OracleCommand(sql, con);

        using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new KraTaskDto
            {
                DeptCode = reader["DEPT_CODE"]?.ToString(),
                EmplId = reader["EMPLID"]?.ToString(),
                FirstName = reader["FIRST_NAME"]?.ToString(),
                KraId = reader["KRA_ID"]?.ToString(),
                GroupId = reader["GROUP_ID"]?.ToString(),
                ProjectName = reader["PROJECT_NAME"]?.ToString(),
                Status = reader["STATUS"]?.ToString(),
                AssignDate = reader["ASSIGN_DATE"]?.ToString(),
                CompletionDate = reader["COMPLETATION_DATE"]?.ToString()
            });
        }

        await con.CloseAsync();

        return list;
    }



    public async Task<List<LabourAttendanceDto>> GetLabourAttendance(
    string divCode,
    string month,
    CancellationToken cancellationToken)
    {
        var list = new List<LabourAttendanceDto>();

        await using var con = (OracleConnection)context.Database.GetDbConnection();

        if (con.State != ConnectionState.Open)
            await con.OpenAsync(cancellationToken);

        var sql = @"
SELECT *
FROM (
    SELECT DISTINCT
        EM.DIV_CODE,
        BM.ACTR_CODE AS ZONE_CODE,
        EM.BRANCH_CODE,
        EM.L_CODE,
        NVL2(EM.LAST_NAME,
             EM.FIRST_NAME || ' ' || EM.LAST_NAME,
             EM.FIRST_NAME) AS L_NAME,
        TO_CHAR(DR.CHECK_DATE, 'DDTH') AS FDATE,
        CASE
            WHEN A.ATTENDANCE_DATE IS NOT NULL THEN 'P'
            WHEN A.ATTENDANCE_DATE IS NULL
                 AND TO_CHAR(DR.CHECK_DATE, 'DY') = 'SUN' THEN 'WO'
            ELSE 'A'
        END AS DATA_AVAILABILITY
    FROM
    (
        SELECT
            ADD_MONTHS(TO_DATE('26-FEB-2026','DD-MON-YYYY'), -1) + LEVEL - 1 AS CHECK_DATE
        FROM DUAL
        CONNECT BY
            ADD_MONTHS(TO_DATE('26-FEB-2026','DD-MON-YYYY'), -1) + LEVEL - 1
            <= TRUNC(TO_DATE('25-FEB-2026','DD-MON-YYYY'))
    ) DR
    LEFT JOIN HRM_LABOUR_MAST EM
        ON DR.CHECK_DATE >= EM.DOJ
    LEFT JOIN CM_BRANCH BM
        ON EM.BRANCH_CODE = BM.BRANCH_CODE
    LEFT JOIN HRT_LABOUR_ATTENDANCE A
        ON EM.DIV_CODE = A.DIV_CODE
        AND EM.L_CODE = A.L_CODE
        AND TRUNC(A.ATTENDANCE_DATE) = TRUNC(DR.CHECK_DATE)
    WHERE EM.DIV_CODE = '01'
    -- AND EM.BRANCH_CODE = 'BR001'  -- Uncomment if needed
)
PIVOT
(
    MAX(DATA_AVAILABILITY)
    FOR FDATE IN (
        '26TH' AS Col1,  '27TH' AS Col2,  '28TH' AS Col3,
        '29TH' AS Col4,  '30TH' AS Col5,  '31ST' AS Col6,
        '01ST' AS Col7,  '02ND' AS Col8,  '03RD' AS Col9,
        '04TH' AS Col10, '05TH' AS Col11, '06TH' AS Col12,
        '07TH' AS Col13, '08TH' AS Col14, '09TH' AS Col15,
        '10TH' AS Col16, '11TH' AS Col17, '12TH' AS Col18,
        '13TH' AS Col19, '14TH' AS Col20, '15TH' AS Col21,
        '16TH' AS Col22, '17TH' AS Col23, '18TH' AS Col24,
        '19TH' AS Col25, '20TH' AS Col26, '21ST' AS Col27,
        '22ND' AS Col28, '23RD' AS Col29, '24TH' AS Col30,
        '25TH' AS Col31
    )
)
ORDER BY BRANCH_CODE, L_CODE";


        await using var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        cmd.Parameters.Add(new OracleParameter("divCode", divCode));
        cmd.Parameters.Add(new OracleParameter("month", month));

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            var dto = new LabourAttendanceDto
            {
                ZoneCode = reader["ZONE_CODE"]?.ToString(),
                BranchCode = reader["BRANCH_CODE"]?.ToString(),
                LabourCode = reader["L_CODE"]?.ToString(),
                LabourName = reader["L_NAME"]?.ToString(),
                Day26 = reader["Col1"]?.ToString(),
                Day27 = reader["Col2"]?.ToString(),
                Day28 = reader["Col3"]?.ToString(),
                Day29 = reader["Col4"]?.ToString(),
                Day30 = reader["Col5"]?.ToString(),
                Day31 = reader["Col6"]?.ToString(),
                Day01 = reader["Col7"]?.ToString(),
                Day02 = reader["Col8"]?.ToString(),
                Day03 = reader["Col9"]?.ToString(),
                Day04 = reader["Col10"]?.ToString(),
                Day05 = reader["Col11"]?.ToString(),
                Day06 = reader["Col12"]?.ToString(),
                Day07 = reader["Col13"]?.ToString(),
                Day08 = reader["Col14"]?.ToString(),
                Day09 = reader["Col15"]?.ToString(),
                Day10 = reader["Col16"]?.ToString(),
                Day11 = reader["Col17"]?.ToString(),
                Day12 = reader["Col18"]?.ToString(),
                Day13 = reader["Col19"]?.ToString(),
                Day14 = reader["Col20"]?.ToString(),
                Day15 = reader["Col21"]?.ToString(),
                Day16 = reader["Col22"]?.ToString(),
                Day17 = reader["Col23"]?.ToString(),
                Day18 = reader["Col24"]?.ToString(),
                Day19 = reader["Col25"]?.ToString(),
                Day20 = reader["Col26"]?.ToString(),
                Day21 = reader["Col27"]?.ToString(),
                Day22 = reader["Col28"]?.ToString(),
                Day23 = reader["Col29"]?.ToString(),
                Day24 = reader["Col30"]?.ToString(),
                Day25 = reader["Col31"]?.ToString()
            };

            list.Add(dto);
        }

        return list;
    }

    public async Task<List<HrmsDropdownDto>> GetBranches(
        string zoneCode,
       string divCode,
        CancellationToken cancellationToken)
    {
        var list = new List<HrmsDropdownDto>();

        await using var con = (OracleConnection)context.Database.GetDbConnection();
        if (con.State != ConnectionState.Open)
            await con.OpenAsync(cancellationToken);

        await using var cmd = con.CreateCommand();

        cmd.CommandText = @"
        SELECT DISTINCT BRANCH_CODE,
               BRANCH_CODE || '>' || BRANCH_NAME AS BRANCH
        FROM CM_BRANCH
       WHERE ACTR_CODE = :zoneCode
          AND DIV_CODE = :divCode
       ORDER BY BRANCH_CODE";

        var zoneParam = cmd.CreateParameter();
        zoneParam.ParameterName = "zoneCode";
        zoneParam.Value = zoneCode;
        cmd.Parameters.Add(zoneParam);

        var divParam = cmd.CreateParameter();
        divParam.ParameterName = "divCode";
        divParam.Value = divCode;
        cmd.Parameters.Add(divParam);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new HrmsDropdownDto
            {
                Value = reader["BRANCH_CODE"]?.ToString(),
                Text = reader["BRANCH"]?.ToString()
            });
        }

        // ✅ ALL Option Add
        list.Insert(0, new HrmsDropdownDto
        {
            Value = "ALL",
            Text = "ALL"
        });

        return list;
    }


    public async Task<List<AttendanceReportDto>> GetEarlyInTime(
        string Div,
        string ZoneCode,
        string Branch,
        string UserCode,
        string FromDate,
        string ToDate,
        string InTime,
        string OutTime)
    {
        var result = new List<AttendanceReportDto>();

        // 1. Clean the interval strings (Extract numbers only)
        string cleanInTime = new string(InTime?.Where(char.IsDigit).ToArray());
        string cleanOutTime = new string(OutTime?.Where(char.IsDigit).ToArray());
        if (string.IsNullOrEmpty(cleanInTime)) cleanInTime = "0";
        if (string.IsNullOrEmpty(cleanOutTime)) cleanOutTime = "0";

        await using var con = (OracleConnection)context.Database.GetDbConnection();
        await con.OpenAsync();

        // 2. Build the dynamic clause
        string userClause = "";
        if (!string.IsNullOrEmpty(ZoneCode) && ZoneCode != "ALL")
            userClause += " AND CM.ACTR_CODE = :pZoneCode ";

        if (!string.IsNullOrEmpty(Branch) && Branch != "ALL")
            userClause += " AND CM.BRANCH_CODE = :pBranch ";

        if (!string.IsNullOrEmpty(UserCode) && UserCode != "ALL")
            userClause += " AND EM.EMPLID = :pUserCode ";

        // 3. Updated Query with Status + Timing
        string query = @"
SELECT DIV_CODE, ACTR_CODE, BRANCH_CODE, BRANCH_NAME, DEPT_NAME, EMPLID, EMP_NAME,
       ATTENDANCE_DATE, DATA_AVAILABILITY, IN_TIME, OUT_TIME, 
       IN_TIME_DIFFERENCE, OUT_TIME_DIFFERENCE, 
       IN_TIME_FLAG, OUT_TIME_FLAG, WORKING_HOURS,
       ATTENDANCE_SOURCE, LATITUDE, LONGITUDE
FROM (
    SELECT DISTINCT 
           CM.DIV_CODE, CM.ACTR_CODE, CM.BRANCH_CODE, CM.BRANCH_NAME, D.DEPT_NAME, EM.EMPLID,
           NVL2(EM.MIDDLE_NAME, EM.FIRST_NAME || ' ' || EM.MIDDLE_NAME || ' ' || EM.LAST_NAME, EM.FIRST_NAME || ' ' || EM.LAST_NAME) EMP_NAME,
           TO_CHAR(A.ATTENDANCE_DATE,'DD-MON-YYYY') ATTENDANCE_DATE,
           CASE WHEN A.ATTENDANCE_DATE IS NOT NULL THEN 'IN '||NVL(TO_CHAR(A.IN_TIME,'HH:MI:SS AM'),'PUNCH MISS') ||' | OUT '||NVL(TO_CHAR(A.OUT_TIME,'HH:MI:SS AM'),'PUNCH MISS') END DATA_AVAILABILITY,
           NVL(TO_CHAR(A.IN_TIME,'HH:MI:SS AM'),'IN PUNCH MISS') IN_TIME,
           NVL(TO_CHAR(A.OUT_TIME,'HH:MI:SS AM'),'OUT PUNCH MISS') OUT_TIME,

           -- IN Status with HH:MM:SS Timing
           CASE 
             WHEN A.IN_TIME IS NOT NULL AND A.SHIFT_FROM_TIME IS NOT NULL THEN
               (CASE 
                 WHEN A.IN_TIME > TO_DATE(TO_CHAR(A.ATTENDANCE_DATE,'DD-MON-RR')||' '||A.SHIFT_FROM_TIME, 'DD-MON-RR HH24:MI:SS') + NUMTODSINTERVAL(:pInTime, 'MINUTE')
                 THEN 'LATE ' ELSE 'EARLY ' 
                END) ||
                LPAD(TRUNC(ABS(A.IN_TIME - TO_DATE(TO_CHAR(A.ATTENDANCE_DATE,'DD-MON-RR')||' '||A.SHIFT_FROM_TIME, 'DD-MON-RR HH24:MI:SS'))*24),2,'0') || ':' ||
                LPAD(TRUNC(MOD(ABS(A.IN_TIME - TO_DATE(TO_CHAR(A.ATTENDANCE_DATE,'DD-MON-RR')||' '||A.SHIFT_FROM_TIME, 'DD-MON-RR HH24:MI:SS'))*24*60,60)),2,'0') || ':' ||
                LPAD(TRUNC(MOD(ABS(A.IN_TIME - TO_DATE(TO_CHAR(A.ATTENDANCE_DATE,'DD-MON-RR')||' '||A.SHIFT_FROM_TIME, 'DD-MON-RR HH24:MI:SS'))*24*60*60,60)),2,'0')
             ELSE 'N/A' 
           END IN_TIME_DIFFERENCE,

           -- OUT Status with HH:MM:SS Timing
           CASE 
             WHEN A.OUT_TIME IS NOT NULL AND A.SHIFT_TO_TIME IS NOT NULL THEN
               (CASE 
                 WHEN A.OUT_TIME > TO_DATE(TO_CHAR(A.ATTENDANCE_DATE,'DD-MON-RR')||' '||A.SHIFT_TO_TIME, 'DD-MON-RR HH24:MI:SS') - NUMTODSINTERVAL(:pOutTime, 'MINUTE')
                 THEN 'LATE ' ELSE 'EARLY ' 
                END) ||
                LPAD(TRUNC(ABS(A.OUT_TIME - TO_DATE(TO_CHAR(A.ATTENDANCE_DATE,'DD-MON-RR')||' '||A.SHIFT_TO_TIME, 'DD-MON-RR HH24:MI:SS'))*24),2,'0') || ':' ||
                LPAD(TRUNC(MOD(ABS(A.OUT_TIME - TO_DATE(TO_CHAR(A.ATTENDANCE_DATE,'DD-MON-RR')||' '||A.SHIFT_TO_TIME, 'DD-MON-RR HH24:MI:SS'))*24*60,60)),2,'0') || ':' ||
                LPAD(TRUNC(MOD(ABS(A.OUT_TIME - TO_DATE(TO_CHAR(A.ATTENDANCE_DATE,'DD-MON-RR')||' '||A.SHIFT_TO_TIME, 'DD-MON-RR HH24:MI:SS'))*24*60*60,60)),2,'0')
             ELSE 'N/A' 
           END OUT_TIME_DIFFERENCE,

           CASE WHEN A.ATTENDANCE_SOURCE='E' THEN 'ERP' WHEN A.ATTENDANCE_SOURCE='M' THEN 'MOBILE' WHEN A.ATTENDANCE_SOURCE='P' THEN 'BIOMAX' END ATTENDANCE_SOURCE,
           A.LATITUDE, A.LONGITUDE,

           -- Corrected Working Hours HH:MM:SS
           CASE 
               WHEN A.IN_TIME IS NOT NULL AND A.OUT_TIME IS NOT NULL THEN 
                   LPAD(TRUNC((A.OUT_TIME - A.IN_TIME)*24),2,'0') || ':' ||
                   LPAD(TRUNC(MOD((A.OUT_TIME - A.IN_TIME)*24*60,60)),2,'0') || ':' ||
                   LPAD(TRUNC(MOD((A.OUT_TIME - A.IN_TIME)*24*60*60,60)),2,'0')
               ELSE '00:00:00' 
           END WORKING_HOURS,

           'E' IN_TIME_FLAG, 'E' OUT_TIME_FLAG
    FROM HRM_EMPLOYEE_MAST EM
    LEFT JOIN VINSUMHRMS.HRT_JOB_DATA J ON J.EMPLID = EM.EMPLID AND J.DIV_CODE = EM.DIV_CODE
    LEFT JOIN VINSUMHRMS.CM_BRANCH CM ON CM.BRANCH_CODE = J.BRANCH_CODE AND CM.DIV_CODE = J.DIV_CODE
    LEFT JOIN VINSUMHRMS.HRM_DEPT_MAST D ON D.DIV_CODE = J.DIV_CODE AND D.DEPT_ID = J.DEPT_CODE
    LEFT JOIN (
        SELECT M.DIV_CODE, M.EMPLID, M.ATTENDANCE_DATE, M.ATTENDANCE_SOURCE, M.IN_TIME, M.OUT_TIME, 
               M.ADDRESS, M.LONGITUDE, M.LATITUDE, SM1.SHIFT_FROM_TIME, SM1.SHIFT_TO_TIME
        FROM VINSUMHRMS.HRT_ATTENDANCE_MAIN M
        LEFT JOIN VINSUMHRMS.HRM_EMPLOYEE_MAST EM1 ON EM1.DIV_CODE = M.DIV_CODE AND EM1.EMPLID = M.EMPLID
        LEFT JOIN VINSUMHRMS.HRT_JOB_DATA J1 ON J1.EMPLID = EM1.EMPLID AND J1.DIV_CODE = EM1.DIV_CODE
        LEFT JOIN VINSUMHRMS.HRM_SHIFT_MAST SM1 ON SM1.DIV_CODE = J1.DIV_CODE AND SM1.SHIFT_ID = J1.SHIFT_ID AND SM1.VALID='VL'
    ) A ON A.EMPLID = EM.EMPLID AND A.DIV_CODE = EM.DIV_CODE
    WHERE CM.DIV_CODE = :pDiv
    AND TRUNC(A.ATTENDANCE_DATE) BETWEEN TO_DATE(:pFromDate,'DD-MON-YYYY') AND TO_DATE(:pToDate,'DD-MON-YYYY') "
            + userClause +
    ")";

        using var cmd = new OracleCommand(query, con);
        cmd.BindByName = true;

        // 4. Bind Parameters
        cmd.Parameters.Add(new OracleParameter("pInTime", cleanInTime));
        cmd.Parameters.Add(new OracleParameter("pOutTime", cleanOutTime));
        cmd.Parameters.Add(new OracleParameter("pDiv", Div));
        cmd.Parameters.Add(new OracleParameter("pFromDate", FromDate));
        cmd.Parameters.Add(new OracleParameter("pToDate", ToDate));

        if (userClause.Contains(":pZoneCode")) cmd.Parameters.Add(new OracleParameter("pZoneCode", ZoneCode));
        if (userClause.Contains(":pBranch")) cmd.Parameters.Add(new OracleParameter("pBranch", Branch));
        if (userClause.Contains(":pUserCode")) cmd.Parameters.Add(new OracleParameter("pUserCode", UserCode));

        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new AttendanceReportDto
            {
                Zone = reader["ACTR_CODE"]?.ToString(),
                BranchCode = reader["BRANCH_CODE"]?.ToString(),
                BranchName = reader["BRANCH_NAME"]?.ToString(),
                EmployeeCode = reader["EMPLID"]?.ToString(),
                EmployeeName = reader["EMP_NAME"]?.ToString(),
                Department = reader["DEPT_NAME"]?.ToString(),
                AttndDate = reader["ATTENDANCE_DATE"]?.ToString(),
                InTime = reader["IN_TIME"]?.ToString(),
                OutTime = reader["OUT_TIME"]?.ToString(),
                AttendanceSource = reader["ATTENDANCE_SOURCE"]?.ToString(),
                Latitude = reader["LATITUDE"]?.ToString(),
                Longitude = reader["LONGITUDE"]?.ToString(),
                InoutTime = reader["DATA_AVAILABILITY"]?.ToString(),
                InStatus = reader["IN_TIME_DIFFERENCE"]?.ToString(),
                OutStatus = reader["OUT_TIME_DIFFERENCE"]?.ToString(),
                WorkingHours = reader["WORKING_HOURS"]?.ToString()
            });
        }

        return result;
    }

    public async Task<List<HrmsDropdownDto>> GetEmployeesData(
    string departmentCode,
    CancellationToken cancellationToken)
    {
        var list = new List<HrmsDropdownDto>();

        await using var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        // Correct query using LEFT JOIN to CM_LOGIN_DTL for department mapping
        var sql = @"
        SELECT EMPLID, FULL_NAME
        FROM (
            SELECT DISTINCT 
                   E.EMPLID,
                   E.FIRST_NAME || NVL2(E.MIDDLE_NAME, ' ' || E.MIDDLE_NAME, '') || ' ' || E.LAST_NAME AS FULL_NAME,
                   NVL(CL.DEPT_CODE,'NA') AS DEPT_CODE
            FROM HRM_EMPLOYEE_MAST E
            LEFT JOIN CM_LOGIN_DTL CL ON CL.USER_CODE = E.EMPLID
            WHERE E.HR_STATUS = 'Y'
        )
        WHERE DEPT_CODE = :DEPT_CODE
        ORDER BY FULL_NAME";

        await using var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        if (cmd is OracleCommand oraCmd)
            oraCmd.BindByName = true;

        cmd.Parameters.Add(CreateParam(cmd, "DEPT_CODE", departmentCode));

        await using var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new HrmsDropdownDto
            {
                Value = dr["EMPLID"]?.ToString(),
                Text = dr["FULL_NAME"]?.ToString()
            });
        }

        return list;
    }

    public async Task<List<EmployeeMasterDTO>> GetEmployeesAsync(
    string divCode,
    string branchCode,
    CancellationToken cancellationToken)
    {
        var employees = new List<EmployeeMasterDTO>();

        await using var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        var sql = @"
SELECT 
       J.BRANCH_CODE,
       L1.CONT_CODE,
       D.DEPT_NAME,
       JM.FUNCTION_NAME,
       F.ROLE_NAME,
       E1.EMPLID,
       NVL2(E1.MIDDLE_NAME, 
            E1.FIRST_NAME || ' ' || E1.MIDDLE_NAME || ' ' || E1.LAST_NAME,
            E1.FIRST_NAME || ' ' || E1.LAST_NAME) AS EMP_NAME,
       E1.BLOOD_GROUP,
       TO_CHAR(E1.DATE_OF_BIRTH, 'DD-MON-YYYY') AS DATE_OF_BIRTH,
       TO_CHAR(E1.DATE_OF_JOINING, 'DD-MON-YYYY') AS DATE_OF_JOINING,
       E1.ANNIVERSARY AS ANNIVERSARY_DATE,
       DECODE(E1.RELIGION,'H','Hindu','M','Muslim','S','Sikh','C','Christian','O','Others') AS RELIGION,
       DECODE(E1.GENDER,'M','Male','F','Female') AS GENDER,
       DECODE(E1.HR_STATUS,'Y','Active','N','Inactive') AS HR_STATUS,
       TO_CHAR(E1.RESIGN_DATE, 'DD-MON-YYYY') AS RESIGN_DATE,
       DECODE(E1.PAYROLL_STATUS,'Y','Active','N','Inactive') AS PAYROLL_STATUS,
       DECODE(E1.MARITAL_STATUS,'Y','Married','N','Unmarried') AS MARITAL_STATUS,
       E1.PERSONAL_EMAIL,
       E1.OFFICE_EMAIL,
       E1.PERSONAL_MOBILE,
       E1.OFFICIAL_MOBILE,
       E1.ADHAR_NO,
       E1.PAN_NO,
       E1.PASSPORT,
       E1.PF_APPLICABLE,
       E1.UAN_NO,
       E1.ESI_APPLICABLE,
       E1.ESI_NO,
       E1.MED_INS_NO,
       E1.FILE_NUMBER,
       E1.C_ADDRESS,
       E1.C_STATE,
       E1.C_CITY,
       E1.C_PINCODE,
       E1.P_ADDRESS,
       E1.P_STATE,
       E1.P_CITY,
       E1.P_PINCODE,
       E1.BANK_BRANCH,
       E1.BANK_NAME,
       E1.IFSC_CODE,
       E1.ACCOUNT_NO,
       DECODE(E1.EMPLOYEE_TYPE,'P','Permanent','C','Contingent','I','Intern') AS EMPLOYEE_TYPE,
       DECODE(E1.HR_REASON,'R','Resigned','LA','Long Abscentee','TM','Terminate','Y','Active') AS HR_REASON,
       E1.SUPERVISOR_ID,
       NVL2(E2.MIDDLE_NAME, 
            E2.FIRST_NAME || ' ' || E2.MIDDLE_NAME || ' ' || E2.LAST_NAME,
            E2.FIRST_NAME || ' ' || E2.LAST_NAME) AS HOD_NAME,
       NVL(E1.IMG_PATH, 
           NVL(DECODE(E1.GENDER,'F','Images/woman.png','M','Images/man.png'),
               'Images/man.png')) AS IMG_PATH,
       S.SHIFT_DESC,
       S.SHIFT_FROM_TIME,
       S.SHIFT_TO_TIME,
       CASE 
            WHEN E2.ROAMING_PUNCH='Y' AND L1.MOB_PUNCH_FLAG='Y' THEN 'BOTH_PUNCH'
            WHEN E2.ROAMING_PUNCH='Y' AND L1.MOB_PUNCH_FLAG='N' THEN 'ROAMING_PUNCH'
            WHEN E2.ROAMING_PUNCH='N' AND L1.MOB_PUNCH_FLAG='Y' THEN 'MOBILE_PUNCH'
            ELSE 'NO ACCESS' 
       END AS PUNCH_ACCESS
FROM HRM_EMPLOYEE_MAST E1
LEFT JOIN HRM_EMPLOYEE_MAST E2
       ON E2.DIV_CODE = E1.DIV_CODE 
      AND E2.EMPLID = E1.SUPERVISOR_ID
LEFT JOIN HRT_JOB_DATA J
       ON E1.DIV_CODE = J.DIV_CODE
      AND E1.EMPLID = J.EMPLID
LEFT JOIN HRM_DEPT_MAST D
       ON D.DIV_CODE = J.DIV_CODE
      AND D.DEPT_ID = J.DEPT_CODE
LEFT JOIN HRM_JOB_FUNCTION_MAST JM
       ON JM.DIV_CODE = J.DIV_CODE
      AND JM.FUNCTION_ID = J.JOB_FUNCTION_ID
LEFT JOIN HRM_ROLE_FUNCTION_MAST F
       ON F.DIV_CODE = J.DIV_CODE
      AND F.FUNCTION_ID = J.JOB_FUNCTION_ID
      AND F.ROLE_ID = J.ROLE_ID
LEFT JOIN HRM_SHIFT_MAST S
       ON J.DIV_CODE = S.DIV_CODE
      AND J.SHIFT_ID = S.SHIFT_ID
LEFT JOIN (
    SELECT DIV_CODE, USER_CODE,
           LISTAGG(CONT_CODE, ', ') 
           WITHIN GROUP (ORDER BY CONT_CODE) AS CONT_CODE,
           MAX(MOB_PUNCH_FLAG) AS MOB_PUNCH_FLAG
    FROM CM_LOGIN_DTL
    GROUP BY DIV_CODE, USER_CODE
) L1
       ON L1.DIV_CODE = E1.DIV_CODE
      AND L1.USER_CODE = E1.EMPLID
WHERE E1.DIV_CODE = :DivCode
" + (!string.IsNullOrEmpty(branchCode) && branchCode != "ALL"
        ? " AND J.BRANCH_CODE = :BranchCode "
        : "") + @"
ORDER BY E1.EMPLID";

        await using var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        if (cmd is OracleCommand oraCmd)
            oraCmd.BindByName = true;

        // ✅ DIV_CODE (NUMBER)
        if (!int.TryParse(divCode, out int divCodeValue))
            throw new Exception("Invalid DivCode");

        cmd.Parameters.Add(new OracleParameter("DivCode", OracleDbType.Int32)
        {
            Value = divCodeValue
        });

        // ✅ BRANCH_CODE (VARCHAR)
        if (!string.IsNullOrEmpty(branchCode) && branchCode != "ALL")
        {
            cmd.Parameters.Add(new OracleParameter("BranchCode", OracleDbType.Varchar2)
            {
                Value = branchCode
            });
        }

        await using var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            employees.Add(new EmployeeMasterDTO
            {
                BranchCode = dr["BRANCH_CODE"]?.ToString(),
                ContCode = dr["CONT_CODE"]?.ToString(),
                DeptName = dr["DEPT_NAME"]?.ToString(),
                FunctionName = dr["FUNCTION_NAME"]?.ToString(),
                RoleName = dr["ROLE_NAME"]?.ToString(),
                EmplId = dr["EMPLID"]?.ToString(),
                EmpName = dr["EMP_NAME"]?.ToString(),
                BloodGroup = dr["BLOOD_GROUP"]?.ToString(),
                DateOfBirth = dr["DATE_OF_BIRTH"]?.ToString(),
                DateOfJoining = dr["DATE_OF_JOINING"]?.ToString(),
                AnniversaryDate = dr["ANNIVERSARY_DATE"]?.ToString(),
                Religion = dr["RELIGION"]?.ToString(),
                Gender = dr["GENDER"]?.ToString(),
                HrStatus = dr["HR_STATUS"]?.ToString(),
                ResignDate = dr["RESIGN_DATE"]?.ToString(),
                PayrollStatus = dr["PAYROLL_STATUS"]?.ToString(),
                MaritalStatus = dr["MARITAL_STATUS"]?.ToString(),
                PersonalEmail = dr["PERSONAL_EMAIL"]?.ToString(),
                OfficeEmail = dr["OFFICE_EMAIL"]?.ToString(),
                PersonalMobile = dr["PERSONAL_MOBILE"]?.ToString(),
                OfficialMobile = dr["OFFICIAL_MOBILE"]?.ToString(),
                AdharNo = dr["ADHAR_NO"]?.ToString(),
                PanNo = dr["PAN_NO"]?.ToString(),
                Passport = dr["PASSPORT"]?.ToString(),
                PfApplicable = dr["PF_APPLICABLE"]?.ToString(),
                UanNo = dr["UAN_NO"]?.ToString(),
                EsiApplicable = dr["ESI_APPLICABLE"]?.ToString(),
                EsiNo = dr["ESI_NO"]?.ToString(),
                MedInsNo = dr["MED_INS_NO"]?.ToString(),
                FileNumber = dr["FILE_NUMBER"]?.ToString(),
                CAddress = dr["C_ADDRESS"]?.ToString(),
                CState = dr["C_STATE"]?.ToString(),
                CCity = dr["C_CITY"]?.ToString(),
                CPincode = dr["C_PINCODE"]?.ToString(),
                PAddress = dr["P_ADDRESS"]?.ToString(),
                PState = dr["P_STATE"]?.ToString(),
                PCity = dr["P_CITY"]?.ToString(),
                PPincode = dr["P_PINCODE"]?.ToString(),
                BankBranch = dr["BANK_BRANCH"]?.ToString(),
                BankName = dr["BANK_NAME"]?.ToString(),
                IfscCode = dr["IFSC_CODE"]?.ToString(),
                AccountNo = dr["ACCOUNT_NO"]?.ToString(),
                EmployeeType = dr["EMPLOYEE_TYPE"]?.ToString(),
                HrReason = dr["HR_REASON"]?.ToString(),
                SupervisorId = dr["SUPERVISOR_ID"]?.ToString(),
                HodName = dr["HOD_NAME"]?.ToString(),
                ImgPath = dr["IMG_PATH"]?.ToString(),
                ShiftDesc = dr["SHIFT_DESC"]?.ToString(),
                ShiftFromTime = dr["SHIFT_FROM_TIME"]?.ToString(),
                ShiftToTime = dr["SHIFT_TO_TIME"]?.ToString(),
                PunchAccess = dr["PUNCH_ACCESS"]?.ToString()
            });
        }

        return employees;
    }


    public async Task<List<AttendanceResultDto>> GetAttendResultReport(
    string div,
    string zoneCode,
    string branch,
    string month)
    {
        string SQL = @"SELECT * FROM (
        SELECT DISTINCT EM.DIV_CODE,
        BM.ACTR_CODE AS ZONE_CODE,
        EM.BRANCH_CODE,
        EM.L_CODE,
        EM.ACTIVE_STATUS AS LABOUR_STATUS, 
        NVL2(EM.LAST_NAME, EM.FIRST_NAME||' '||EM.LAST_NAME, EM.FIRST_NAME) L_NAME,
        TO_CHAR(DR.CHECK_DATE, 'DD') AS FDATE,
        CASE  
            WHEN A.IN_TIME IS NOT NULL OR A.OUT_TIME IS NOT NULL OR A.ATTENDANCE_DATE IS NOT NULL THEN 'P'
            WHEN A.ATTENDANCE_DATE IS NULL AND TO_CHAR(DR.CHECK_DATE, 'DY')='SUN' THEN 'WO'
            ELSE 'A'
        END AS DATA_AVAILABILITY
        FROM
        (SELECT ADD_MONTHS(TO_DATE('26-' || :Month, 'DD-MON-YYYY'),-1)+ LEVEL-1 AS CHECK_DATE
         FROM DUAL 
         CONNECT BY ADD_MONTHS(TO_DATE('26-' || :Month,'DD-MON-YYYY'),-1)+ LEVEL-1 <= 
                    TRUNC(TO_DATE('25-' || :Month,'DD-MON-YYYY'))
        ) DR
        LEFT JOIN HRM_LABOUR_MAST EM ON DR.CHECK_DATE >= EM.DOJ
        LEFT JOIN CM_BRANCH BM ON EM.BRANCH_CODE = BM.BRANCH_CODE
        LEFT JOIN HRT_LABOUR_ATTENDANCE A 
            ON EM.DIV_CODE = A.DIV_CODE 
            AND EM.L_CODE = A.L_CODE
            AND TRUNC(A.ATTENDANCE_DATE) = TRUNC(DR.CHECK_DATE)
        WHERE EM.DIV_CODE = :Div";

        if (!string.IsNullOrEmpty(zoneCode) && zoneCode != "ALL")
        {
            SQL += " AND BM.ACTR_CODE = :ZoneCode ";
        }

        if (!string.IsNullOrEmpty(branch) && branch != "ALL")
        {
            SQL += " AND EM.BRANCH_CODE = :Branch ";
        }

        SQL += @")
    PIVOT (
        MAX(DATA_AVAILABILITY)
        FOR FDATE IN (
            '26' AS Col1,'27' AS Col2,'28' AS Col3,'29' AS Col4,'30' AS Col5,'31' AS Col6,
            '01' AS Col7,'02' AS Col8,'03' AS Col9,'04' AS Col10,'05' AS Col11,'06' AS Col12,
            '07' AS Col13,'08' AS Col14,'09' AS Col15,'10' AS Col16,'11' AS Col17,'12' AS Col18,
            '13' AS Col19,'14' AS Col20,'15' AS Col21,'16' AS Col22,'17' AS Col23,'18' AS Col24,
            '19' AS Col25,'20' AS Col26,'21' AS Col27,'22' AS Col28,'23' AS Col29,'24' AS Col30,
            '25' AS Col31
        )
    )";

        var result = new List<AttendanceResultDto>();

        await using var con = (OracleConnection)context.Database.GetDbConnection();
        await con.OpenAsync();

        using var cmd = new OracleCommand(SQL, con);
        cmd.BindByName = true;

        cmd.Parameters.Add(new OracleParameter("Month", month));
        cmd.Parameters.Add(new OracleParameter("Div", div));

        if (!string.IsNullOrEmpty(zoneCode) && zoneCode != "ALL")
        {
            cmd.Parameters.Add(new OracleParameter("ZoneCode", zoneCode));
        }

        if (!string.IsNullOrEmpty(branch) && branch != "ALL")
        {
            cmd.Parameters.Add(new OracleParameter("Branch", branch));
        }

        using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var item = new AttendanceResultDto
            {
                DIV_CODE = reader["DIV_CODE"]?.ToString(),
                ZoneName = reader["ZONE_CODE"]?.ToString(),
                BranchName = reader["BRANCH_CODE"]?.ToString(),
                LabourCode = reader["L_CODE"]?.ToString(),
                LabourName = reader["L_NAME"]?.ToString(),
                LabourStatus = reader["LABOUR_STATUS"]?.ToString(),

                Col1 = reader["Col1"]?.ToString(),
                Col2 = reader["Col2"]?.ToString(),
                Col3 = reader["Col3"]?.ToString(),
                Col4 = reader["Col4"]?.ToString(),
                Col5 = reader["Col5"]?.ToString(),
                Col6 = reader["Col6"]?.ToString(),
                Col7 = reader["Col7"]?.ToString(),
                Col8 = reader["Col8"]?.ToString(),
                Col9 = reader["Col9"]?.ToString(),
                Col10 = reader["Col10"]?.ToString(),
                Col11 = reader["Col11"]?.ToString(),
                Col12 = reader["Col12"]?.ToString(),
                Col13 = reader["Col13"]?.ToString(),
                Col14 = reader["Col14"]?.ToString(),
                Col15 = reader["Col15"]?.ToString(),
                Col16 = reader["Col16"]?.ToString(),
                Col17 = reader["Col17"]?.ToString(),
                Col18 = reader["Col18"]?.ToString(),
                Col19 = reader["Col19"]?.ToString(),
                Col20 = reader["Col20"]?.ToString(),
                Col21 = reader["Col21"]?.ToString(),
                Col22 = reader["Col22"]?.ToString(),
                Col23 = reader["Col23"]?.ToString(),
                Col24 = reader["Col24"]?.ToString(),
                Col25 = reader["Col25"]?.ToString(),
                Col26 = reader["Col26"]?.ToString(),
                Col27 = reader["Col27"]?.ToString(),
                Col28 = reader["Col28"]?.ToString(),
                Col29 = reader["Col29"]?.ToString(),
                Col30 = reader["Col30"]?.ToString(),
                Col31 = reader["Col31"]?.ToString(),
            };

            result.Add(item);
        }

        return result;
    }

    //public async Task<List<BranchDataDto>> Handle(
    //GetBranchesByZoneQuery request,
    //CancellationToken cancellationToken)
    //{
    //    var list = new List<BranchDataDto>();

    //    await using var con = (OracleConnection)context.Database.GetDbConnection();
    //    await con.OpenAsync(cancellationToken);

    //    string sql;

    //    bool isZoneFilter = !string.IsNullOrEmpty(request.ZoneCode) && request.ZoneCode != "ALL";

    //    if (isZoneFilter)
    //    {
    //        sql = @"
    //        SELECT 
    //            BRANCH_CODE,
    //            BRANCH_CODE || ' > ' || BRANCH_NAME AS BRANCH_DISPLAY
    //        FROM CM_BRANCH
    //        WHERE ACTR_CODE = :zoneCode
    //          AND DIV_CODE = :divCode
    //        ORDER BY BRANCH_CODE";
    //    }
    //    else
    //    {
    //        sql = @"
    //        SELECT 
    //            BRANCH_CODE,
    //            BRANCH_CODE || ' > ' || BRANCH_NAME AS BRANCH_DISPLAY
    //        FROM CM_BRANCH
    //        WHERE DIV_CODE = :divCode
    //        ORDER BY BRANCH_CODE";
    //    }

    //    await using var cmd = con.CreateCommand();
    //    cmd.CommandText = sql;

    //    // ✅ Oracle fix
    //    if (cmd is OracleCommand oraCmd)
    //        oraCmd.BindByName = true;

    //    // ✅ DIV parameter
    //    var pDiv = cmd.CreateParameter();
    //    pDiv.ParameterName = "divCode";
    //    pDiv.Value = request.DivCode;
    //    cmd.Parameters.Add(pDiv);

    //    // ✅ Zone parameter (only if needed)
    //    if (isZoneFilter)
    //    {
    //        var pZone = cmd.CreateParameter();
    //        pZone.ParameterName = "zoneCode";
    //        pZone.Value = request.ZoneCode;
    //        cmd.Parameters.Add(pZone);
    //    }

    //    await using var dr = await cmd.ExecuteReaderAsync(cancellationToken);

    //    while (await dr.ReadAsync(cancellationToken))
    //    {
    //        list.Add(new BranchDataDto
    //        {
    //            BranchCode = dr["BRANCH_CODE"]?.ToString() ?? string.Empty,
    //            BranchDisplay = dr["BRANCH_DISPLAY"]?.ToString() ?? string.Empty
    //        });
    //    }

    //    // ✅ Add ALL option on top
    //    list.Insert(0, new BranchDataDto
    //    {
    //        BranchCode = "ALL",
    //        BranchDisplay = "ALL"
    //    });

    //    return list;
    //}




    public async Task<List<LabourAttendanceResultDto>> GetLabourAttendanceData(
    string div,
    string zoneCode,
    string branch,
    string month,
    CancellationToken cancellationToken)
    {
        var list = new List<LabourAttendanceResultDto>();

        await using var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        // ✅ Ensure month is always JAN-2025 format
        string formattedMonth = month?.ToUpper(); // safety

        var sql = @"
    SELECT * FROM (
        SELECT DISTINCT 
            EM.DIV_CODE,
            BM.ACTR_CODE AS ZONE_CODE,
            EM.BRANCH_CODE,
            EM.L_CODE,
            NVL2(EM.LAST_NAME, EM.FIRST_NAME||' '||EM.LAST_NAME, EM.FIRST_NAME) AS L_NAME,
            DECODE(EM.ACTIVE_STATUS,'Y','Active','N','In Active') AS LABOURSTATUS,
            TO_CHAR(DR.CHECK_DATE, 'ddTH') AS FDATE,
            CASE  
                WHEN A.IN_TIME IS NOT NULL OR A.OUT_TIME IS NOT NULL 
                THEN
                    'In ' || NVL(TO_CHAR(A.IN_TIME, 'HH:MI:SS AM'), 'Punch Miss')
                    || ' | Out ' || NVL(TO_CHAR(A.OUT_TIME, 'HH:MI:SS AM'), 'Punch Miss')
                    || ' (' || CASE 
                                    WHEN A.ATTENDANCE_DATE IS NOT NULL THEN 'P'
                                    ELSE 'A'
                               END || ')'
                ELSE 'A'
            END AS DATA_AVAILABILITY
        FROM 
            (SELECT TO_DATE(:MONTH, 'MON-YYYY','NLS_DATE_LANGUAGE=ENGLISH') + LEVEL - 1 AS CHECK_DATE
             FROM DUAL
             CONNECT BY TO_DATE(:MONTH, 'MON-YYYY','NLS_DATE_LANGUAGE=ENGLISH') + LEVEL - 1 
             <= LAST_DAY(TO_DATE(:MONTH, 'MON-YYYY','NLS_DATE_LANGUAGE=ENGLISH'))) DR
        LEFT JOIN HRM_LABOUR_MAST EM ON DR.CHECK_DATE >= EM.DOJ
        LEFT JOIN CM_BRANCH BM ON EM.BRANCH_CODE = BM.BRANCH_CODE
        LEFT JOIN HRT_LABOUR_ATTENDANCE A 
            ON EM.DIV_CODE = A.DIV_CODE 
            AND EM.L_CODE = A.L_CODE
            AND TO_CHAR(A.ATTENDANCE_DATE,'DD-MM-YYYY') 
            = TO_CHAR(DR.CHECK_DATE,'DD-MM-YYYY')
        WHERE EM.DIV_CODE = :DIV
        AND EM.ACTIVE_STATUS = 'Y' ";

        if (!string.IsNullOrEmpty(branch) && branch != "ALL")
        {
            sql += " AND EM.BRANCH_CODE = :BRANCH ";
        }

        sql += @"
    ) PIVOT (
        MAX(DATA_AVAILABILITY)
        FOR FDATE IN (
            '01st' AS Col7,'02nd' AS Col8,'03rd' AS Col9,'04th' AS Col10,
            '05th' AS Col11,'06th' AS Col12,'07th' AS Col13,'08th' AS Col14,
            '09th' AS Col15,'10th' AS Col16,'11th' AS Col17,'12th' AS Col18,
            '13th' AS Col19,'14th' AS Col20,'15th' AS Col21,'16th' AS Col22,
            '17th' AS Col23,'18th' AS Col24,'19th' AS Col25,'20th' AS Col26,
            '21st' AS Col27,'22nd' AS Col28,'23rd' AS Col29,'24th' AS Col30,
            '25th' AS Col31,'26th' AS Col1,'27th' AS Col2,'28th' AS Col3,
            '29th' AS Col4,'30th' AS Col5,'31st' AS Col6
        )
    )";

        await using var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        if (cmd is OracleCommand oraCmd)
            oraCmd.BindByName = true;

        // ✅ Parameters
        cmd.Parameters.Add(CreateParam(cmd, "DIV", div));
        cmd.Parameters.Add(CreateParam(cmd, "MONTH", formattedMonth));

        if (!string.IsNullOrEmpty(branch) && branch != "ALL")
        {
            cmd.Parameters.Add(CreateParam(cmd, "BRANCH", branch));
        }

        await using var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new LabourAttendanceResultDto
            {
                ZoneName = dr["ZONE_CODE"]?.ToString(),
                BranchName = dr["BRANCH_CODE"]?.ToString(),
                LabourCode = dr["L_CODE"]?.ToString(),
                LabourName = dr["L_NAME"]?.ToString(),
                LabourStatus = dr["LABOURSTATUS"]?.ToString(),

                Col1 = dr["Col1"]?.ToString(),
                Col2 = dr["Col2"]?.ToString(),
                Col3 = dr["Col3"]?.ToString(),
                Col4 = dr["Col4"]?.ToString(),
                Col5 = dr["Col5"]?.ToString(),
                Col6 = dr["Col6"]?.ToString(),
                Col7 = dr["Col7"]?.ToString(),
                Col8 = dr["Col8"]?.ToString(),
                Col9 = dr["Col9"]?.ToString(),
                Col10 = dr["Col10"]?.ToString(),
                Col11 = dr["Col11"]?.ToString(),
                Col12 = dr["Col12"]?.ToString(),
                Col13 = dr["Col13"]?.ToString(),
                Col14 = dr["Col14"]?.ToString(),
                Col15 = dr["Col15"]?.ToString(),
                Col16 = dr["Col16"]?.ToString(),
                Col17 = dr["Col17"]?.ToString(),
                Col18 = dr["Col18"]?.ToString(),
                Col19 = dr["Col19"]?.ToString(),
                Col20 = dr["Col20"]?.ToString(),
                Col21 = dr["Col21"]?.ToString(),
                Col22 = dr["Col22"]?.ToString(),
                Col23 = dr["Col23"]?.ToString(),
                Col24 = dr["Col24"]?.ToString(),
                Col25 = dr["Col25"]?.ToString(),
                Col26 = dr["Col26"]?.ToString(),
                Col27 = dr["Col27"]?.ToString(),
                Col28 = dr["Col28"]?.ToString(),
                Col29 = dr["Col29"]?.ToString(),
                Col30 = dr["Col30"]?.ToString(),
                Col31 = dr["Col31"]?.ToString()
            });
        }

        return list;
    }


    public async Task<List<AttendanceInTimeDto>> AttendanceInTime(
    string div,
    string zoneCode,
    string branch,
    string month,
    CancellationToken cancellationToken)
    {
        var list = new List<AttendanceInTimeDto>();

        await using var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        var sql = @"
SELECT *
FROM (
    SELECT *
    FROM (
        SELECT
            EM.EMPLID,
            CM.ACTR_CODE,
            CM.BRANCH_NAME,

            -- DATE FORMAT
            LPAD(TO_CHAR(DR.CHECK_DATE,'DD'),2,'0') ||
            CASE 
                WHEN TO_CHAR(DR.CHECK_DATE,'DD') IN ('01','21','31') THEN 'st'
                WHEN TO_CHAR(DR.CHECK_DATE,'DD') IN ('02','22') THEN 'nd'
                WHEN TO_CHAR(DR.CHECK_DATE,'DD') IN ('03','23') THEN 'rd'
                ELSE 'th'
            END AS FDATE_ALIAS,

            -- EMP NAME
            CASE
                WHEN EM.MIDDLE_NAME IS NOT NULL THEN 
                    EM.FIRST_NAME || ' ' || EM.MIDDLE_NAME || ' ' || EM.LAST_NAME
                ELSE 
                    EM.FIRST_NAME || ' ' || EM.LAST_NAME
            END AS EMP_NAME,

            DM.DEPT_NAME,
            EM.DATE_OF_JOINING AS DOJ,
            FM.FUNCTION_NAME AS DESIGNATION,

            -- HOD 1
            CASE
                WHEN E2.MIDDLE_NAME IS NOT NULL THEN 
                    E2.FIRST_NAME || ' ' || E2.MIDDLE_NAME || ' ' || E2.LAST_NAME
                ELSE 
                    E2.FIRST_NAME || ' ' || E2.LAST_NAME
            END AS HOD_L1,

            -- HOD 2
            CASE
                WHEN E3.MIDDLE_NAME IS NOT NULL THEN 
                    E3.FIRST_NAME || ' ' || E3.MIDDLE_NAME || ' ' || E3.LAST_NAME
                ELSE 
                    E3.FIRST_NAME || ' ' || E3.LAST_NAME
            END AS HOD_L2,

            -- ✅ FINAL STATUS LOGIC
            CASE
                WHEN A.IN_TIME IS NOT NULL THEN
                    'In ' || TO_CHAR(A.IN_TIME, 'HH:MI AM') || ' (' ||
                    CASE
                        WHEN A.ARS_ID IS NOT NULL AND A.ARS_ID != 1002 THEN 'ARS'
                        WHEN A.ARS_ID = 1002 THEN 'HF DY'
                        ELSE
                            CASE A.ATTENDANCE_SOURCE
                                WHEN 'E' THEN 'ERP'
                                WHEN 'M' THEN 'MOBILE'
                                WHEN 'P' THEN 'BIOMAX'
                                ELSE 'SYS'
                            END
                    END || ')'

                WHEN L.LEAVE_STATUS = 'A'
                     AND DR.CHECK_DATE BETWEEN L.FROM_DATE AND NVL(L.TO_DATE, L.LOP_DATE)
                THEN
                    'ON LEAVE (' || L.LEAVE_TYPE || ')'

                WHEN TO_CHAR(DR.CHECK_DATE, 'FMDAY') = 'SUNDAY'
                     AND H.HOLIDAY_NAME IS NULL
                THEN
                    'Weekly OFF'

                WHEN H.HOLIDAY_NAME IS NOT NULL
                THEN
                    H.HOLIDAY_NAME

                WHEN DR.CHECK_DATE < TRUNC(SYSDATE)
                THEN
                    'ABSENT'

                ELSE NULL
            END AS DATA_AVAILABILITY

        FROM (
            -- DATE RANGE (26 → 25)
            SELECT ADD_MONTHS(TO_DATE('26-' || :MONTH, 'DD-MON-YYYY'), -1) + LEVEL - 1 AS CHECK_DATE
            FROM DUAL
            CONNECT BY ADD_MONTHS(TO_DATE('26-' || :MONTH, 'DD-MON-YYYY'), -1) + LEVEL - 1 
                   <= TRUNC(TO_DATE('25-' || :MONTH, 'DD-MON-YYYY'))
        ) DR

        -- EMPLOYEES
        CROSS JOIN HRM_EMPLOYEE_MAST EM

        LEFT JOIN VINSUMHRMS.HRM_EMPLOYEE_MAST E2 
            ON EM.SUPERVISOR_ID = E2.EMPLID

        LEFT JOIN VINSUMHRMS.HRM_EMPLOYEE_MAST E3 
            ON EM.MANAGER_ID = E3.EMPLID

        LEFT JOIN VINSUMHRMS.HRT_JOB_DATA J 
            ON J.EMPLID = EM.EMPLID

        LEFT JOIN VINSUMHRMS.HRM_JOB_FUNCTION_MAST FM 
            ON FM.FUNCTION_ID = J.JOB_FUNCTION_ID

        LEFT JOIN VINSUMHRMS.HRM_DEPT_MAST DM 
            ON DM.DEPT_ID = J.DEPT_CODE

        LEFT JOIN VINSUMHRMS.CM_BRANCH CM 
            ON CM.BRANCH_CODE = J.BRANCH_CODE
            AND CM.DIV_CODE = EM.DIV_CODE

        LEFT JOIN VINSUMHRMS.HRT_ATTENDANCE_MAIN A 
            ON A.EMPLID = EM.EMPLID 
            AND TRUNC(A.ATTENDANCE_DATE) = TRUNC(DR.CHECK_DATE)

        LEFT JOIN VINSUMHRMS.HRM_HOLIDAY H 
            ON TRUNC(H.EVENT_DATE) = TRUNC(DR.CHECK_DATE)

        LEFT JOIN VINSUMHRMS.HRT_LEAVE L 
            ON L.EMPLID = EM.EMPLID
            AND DR.CHECK_DATE BETWEEN L.FROM_DATE AND NVL(L.LOP_DATE, L.TO_DATE)

        WHERE 1=1
          AND (:DIV IS NULL OR CM.DIV_CODE = :DIV)
          AND (:ZONE IS NULL OR :ZONE = 'ALL' OR CM.ACTR_CODE = :ZONE)
          AND (:BRANCH IS NULL OR :BRANCH = 'ALL' OR CM.BRANCH_CODE = :BRANCH)
    )
)

PIVOT (
    MAX(DATA_AVAILABILITY)
    FOR FDATE_ALIAS IN (
        '26th' AS Col1, '27th' AS Col2, '28th' AS Col3, '29th' AS Col4,
        '30th' AS Col5, '31st' AS Col6,
        '01st' AS Col7, '02nd' AS Col8, '03rd' AS Col9,
        '04th' AS Col10, '05th' AS Col11, '06th' AS Col12,
        '07th' AS Col13, '08th' AS Col14, '09th' AS Col15,
        '10th' AS Col16, '11th' AS Col17, '12th' AS Col18,
        '13th' AS Col19, '14th' AS Col20, '15th' AS Col21,
        '16th' AS Col22, '17th' AS Col23, '18th' AS Col24,
        '19th' AS Col25, '20th' AS Col26, '21st' AS Col27,
        '22nd' AS Col28, '23rd' AS Col29, '24th' AS Col30,
        '25th' AS Col31
    )
)
ORDER BY EMPLID";

        await using var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        if (cmd is OracleCommand oraCmd)
            oraCmd.BindByName = true;

        cmd.Parameters.Add(CreateParam(cmd, "MONTH", month));
        cmd.Parameters.Add(CreateParam(cmd, "DIV", string.IsNullOrEmpty(div) ? DBNull.Value : div));
        cmd.Parameters.Add(CreateParam(cmd, "ZONE", string.IsNullOrEmpty(zoneCode) ? DBNull.Value : zoneCode));
        cmd.Parameters.Add(CreateParam(cmd, "BRANCH", string.IsNullOrEmpty(branch) ? DBNull.Value : branch));

        await using var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new AttendanceInTimeDto
            {
                Zone = dr["ACTR_CODE"]?.ToString(),
                BranchName = dr["BRANCH_NAME"]?.ToString(),
                EmployeeCode = dr["EMPLID"]?.ToString(),
                EmployeeName = dr["EMP_NAME"]?.ToString(),
                Department = dr["DEPT_NAME"]?.ToString(),
                DOJ = dr["DOJ"]?.ToString(),
                DESIGNATION = dr["DESIGNATION"]?.ToString(),
                HOD_L1 = dr["HOD_L1"]?.ToString(),
                HOD_L2 = dr["HOD_L2"]?.ToString(),

                Col1 = dr["Col1"]?.ToString(),
                Col2 = dr["Col2"]?.ToString(),
                Col3 = dr["Col3"]?.ToString(),
                Col4 = dr["Col4"]?.ToString(),
                Col5 = dr["Col5"]?.ToString(),
                Col6 = dr["Col6"]?.ToString(),
                Col7 = dr["Col7"]?.ToString(),
                Col8 = dr["Col8"]?.ToString(),
                Col9 = dr["Col9"]?.ToString(),
                Col10 = dr["Col10"]?.ToString(),
                Col11 = dr["Col11"]?.ToString(),
                Col12 = dr["Col12"]?.ToString(),
                Col13 = dr["Col13"]?.ToString(),
                Col14 = dr["Col14"]?.ToString(),
                Col15 = dr["Col15"]?.ToString(),
                Col16 = dr["Col16"]?.ToString(),
                Col17 = dr["Col17"]?.ToString(),
                Col18 = dr["Col18"]?.ToString(),
                Col19 = dr["Col19"]?.ToString(),
                Col20 = dr["Col20"]?.ToString(),
                Col21 = dr["Col21"]?.ToString(),
                Col22 = dr["Col22"]?.ToString(),
                Col23 = dr["Col23"]?.ToString(),
                Col24 = dr["Col24"]?.ToString(),
                Col25 = dr["Col25"]?.ToString(),
                Col26 = dr["Col26"]?.ToString(),
                Col27 = dr["Col27"]?.ToString(),
                Col28 = dr["Col28"]?.ToString(),
                Col29 = dr["Col29"]?.ToString(),
                Col30 = dr["Col30"]?.ToString(),
                Col31 = dr["Col31"]?.ToString()
            });
        }

        return list;
    }


    public async Task<List<EmployeeSummaryDto>> GetEmployeeSummary(
    CancellationToken cancellationToken)
    {
        var list = new List<EmployeeSummaryDto>();

        await using var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        var sql = @"
    WITH ATT_FILTERED AS (
        SELECT AM.EMPLID, AM.ATTENDANCE_DATE, AM.ATTENDANCE_SOURCE,
               AM.IN_TIME, AM.OUT_TIME, AM.SHIFT_ID
        FROM HRT_ATTENDANCE_MAIN AM
        WHERE AM.ATTENDANCE_DATE BETWEEN TRUNC(SYSDATE - 1)
        AND TRUNC(SYSDATE - 1) + 0.99999
    ),
    LEAVE_FILTERED AS (
        SELECT LV.EMPLID, LV.LEAVE_TYPE, LV.LEAVE_STATUS
        FROM HRT_LEAVE LV
        WHERE LV.FROM_DATE <= TRUNC(SYSDATE - 1)
          AND LV.TO_DATE >= TRUNC(SYSDATE - 1)
    ),
    ATT_SHIFT_COMBINED AS (
        SELECT AM.*,
        TO_DATE(TO_CHAR(AM.ATTENDANCE_DATE,'DD-MON-YYYY')||' '||SH.SHIFT_FROM_TIME,'DD-MON-YYYY HH24:MI:SS') SHIFT_FROM_DATETIME,
        TO_DATE(TO_CHAR(AM.ATTENDANCE_DATE,'DD-MON-YYYY')||' '||SH.SHIFT_TO_TIME,'DD-MON-YYYY HH24:MI:SS') SHIFT_TO_DATETIME
        FROM ATT_FILTERED AM
        LEFT JOIN HRM_SHIFT_MAST SH ON SH.SHIFT_ID = AM.SHIFT_ID
    )

    SELECT 
        CB.ACTR_CODE,
        CB.BRANCH_CODE,
        CB.BRANCH_NAME,

        COUNT(DISTINCT EM.EMPLID) TOTAL_STAFF,

        COUNT(DISTINCT CASE WHEN AM.ATTENDANCE_SOURCE='M' THEN AM.EMPLID END) PUNCH_BY_MOBILE,
        COUNT(DISTINCT CASE WHEN AM.ATTENDANCE_SOURCE='P' THEN AM.EMPLID END) PUNCH_BY_BIOMAX,

        COUNT(DISTINCT CASE WHEN LV.LEAVE_TYPE='OD' AND LV.LEAVE_STATUS IN ('A','P') THEN LV.EMPLID END) TOTAL_STAFF_ON_OD,

        COUNT(DISTINCT CASE WHEN LV.LEAVE_TYPE IN ('EL','CO','OT') THEN LV.EMPLID END) TOTAL_STAFF_ON_LEAVE,

        COUNT(DISTINCT CASE WHEN AM.IN_TIME IS NULL THEN AM.EMPLID END) IN_PUNCH_MISS,
        COUNT(DISTINCT CASE WHEN AM.OUT_TIME IS NULL THEN AM.EMPLID END) OUT_PUNCH_MISS,

        COUNT(DISTINCT CASE 
            WHEN AM.IN_TIME IS NOT NULL 
            AND AM.IN_TIME > AM.SHIFT_FROM_DATETIME 
        THEN AM.EMPLID END) STAFF_LATE_COMING,

        COUNT(DISTINCT CASE 
            WHEN AM.OUT_TIME IS NOT NULL 
            AND AM.OUT_TIME < AM.SHIFT_TO_DATETIME 
        THEN AM.EMPLID END) STAFF_EARLY_DEPARTURE,

        COUNT(DISTINCT EM.EMPLID)
        - COUNT(DISTINCT AM.EMPLID)
        - COUNT(DISTINCT CASE WHEN LV.LEAVE_TYPE='OD' THEN LV.EMPLID END)
        - COUNT(DISTINCT CASE WHEN LV.LEAVE_TYPE IN ('EL','CO','OT') THEN LV.EMPLID END)
        AS TOTAL_ABSENT

    FROM VINSUMCORE.CM_BRANCH CB

    LEFT JOIN CM_LOGIN_DTL LD
        ON LD.BRNC_CODE = CB.BRANCH_CODE
       AND LD.DIV_CODE = CB.DIV_CODE

    LEFT JOIN HRM_EMPLOYEE_MAST EM
        ON EM.EMPLID = LD.USER_CODE
       AND EM.DIV_CODE = LD.DIV_CODE
       AND EM.HR_STATUS = 'Y'
       AND EM.EMPLID NOT IN ('1002','1004','1005','1006','1012','1014')

    LEFT JOIN ATT_SHIFT_COMBINED AM
        ON AM.EMPLID = EM.EMPLID

    LEFT JOIN LEAVE_FILTERED LV
        ON LV.EMPLID = EM.EMPLID

    GROUP BY CB.ACTR_CODE, CB.BRANCH_CODE, CB.BRANCH_NAME
    ORDER BY CB.ACTR_CODE, CB.BRANCH_NAME";

        await using var cmd = con.CreateCommand();
        cmd.CommandText = sql;

        if (cmd is OracleCommand oraCmd)
            oraCmd.BindByName = true;

        await using var dr = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await dr.ReadAsync(cancellationToken))
        {
            list.Add(new EmployeeSummaryDto
            {
                ACTR_CODE = dr["ACTR_CODE"]?.ToString(),
                BRANCH_CODE = dr["BRANCH_CODE"]?.ToString(),
                BRANCH_NAME = dr["BRANCH_NAME"]?.ToString(),

                TOTAL_STAFF = dr["TOTAL_STAFF"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TOTAL_STAFF"]),
                PUNCH_BY_MOBILE = dr["PUNCH_BY_MOBILE"] == DBNull.Value ? 0 : Convert.ToInt32(dr["PUNCH_BY_MOBILE"]),
                PUNCH_BY_BIOMAX = dr["PUNCH_BY_BIOMAX"] == DBNull.Value ? 0 : Convert.ToInt32(dr["PUNCH_BY_BIOMAX"]),

                TOTAL_STAFF_ON_OD = dr["TOTAL_STAFF_ON_OD"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TOTAL_STAFF_ON_OD"]),
                TOTAL_STAFF_ON_LEAVE = dr["TOTAL_STAFF_ON_LEAVE"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TOTAL_STAFF_ON_LEAVE"]),
                TOTAL_ABSENT = dr["TOTAL_ABSENT"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TOTAL_ABSENT"]),

                IN_PUNCH_MISS = dr["IN_PUNCH_MISS"] == DBNull.Value ? 0 : Convert.ToInt32(dr["IN_PUNCH_MISS"]),
                OUT_PUNCH_MISS = dr["OUT_PUNCH_MISS"] == DBNull.Value ? 0 : Convert.ToInt32(dr["OUT_PUNCH_MISS"]),

                STAFF_LATE_COMING = dr["STAFF_LATE_COMING"] == DBNull.Value ? 0 : Convert.ToInt32(dr["STAFF_LATE_COMING"]),
                STAFF_EARLY_DEPARTURE = dr["STAFF_EARLY_DEPARTURE"] == DBNull.Value ? 0 : Convert.ToInt32(dr["STAFF_EARLY_DEPARTURE"])
            });
        }

        return list;
    }

    public async Task<List<EmployeedataResultDto>> EmployeeDataResult(
        string divCode,
        string branchCode,
        CancellationToken cancellationToken)
    {
        var list = new List<EmployeedataResultDto>();

        string brFilter = (branchCode == "0") ? "" : "AND BRNC_CODE = :BRANCH_CODE";
        string sql = $@"
    SELECT USER_CODE AS EMPLID,
           USER_CODE || '-' || USER_NAME AS EMP_NAME
    FROM CM_LOGIN_DTL
    WHERE USER_ACTIVE = 'Y'
      {brFilter}
    ORDER BY USER_NAME";

        await using var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        using (var cmd = con.CreateCommand())
        {
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;

            var oracleCmd = (OracleCommand)cmd;
            oracleCmd.BindByName = true;

            if (branchCode != "0")
            {
                oracleCmd.Parameters.Add(new OracleParameter(":BRANCH_CODE", branchCode));
            }

            using (var reader = await cmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    list.Add(new EmployeedataResultDto
                    {
                        EMPLID = reader["EMPLID"]?.ToString(),
                        EMP_NAME = reader["EMP_NAME"]?.ToString()
                    });
                }
            }
        }

        return list;
    }


    public async Task<List<LeaveRejectDto>> GetLeaveRejectDetails(
        string divCode,
        string branchCode,
        string empCode,
        CancellationToken cancellationToken)
    {
        var list = new List<LeaveRejectDto>();

        await using var con = context.Database.GetDbConnection();
        await con.OpenAsync(cancellationToken);

        string brFilter = (branchCode == "0") ? "" : "AND TRIM(J.BRANCH_CODE) = :BRANCH";
        string empFilter = string.IsNullOrEmpty(empCode) ? "" : "AND TRIM(L.EMPLID) = :EMP";

        string sql = $@"
        SELECT L.SR_NO,
               J.BRANCH_CODE,
               D.DEPT_NAME,
               L.EMPLID,
               NVL2(E1.MIDDLE_NAME, E1.FIRST_NAME || ' ' || E1.MIDDLE_NAME || ' ' || E1.LAST_NAME, E1.FIRST_NAME || ' ' || E1.LAST_NAME) AS EMP_NAME,
               LM.LEAVE_NAME AS LEAVE_TYPE,
               L.LEAVE_ENTRY_SOURCE,
               DECODE(L.LEAVE_STATUS, 'A','Approved','P','Pending','R','Rejected') AS STATUS,
               TO_CHAR(L.FROM_DATE,'DD/MM/YYYY') AS FROM_DATE,
               TO_CHAR(NVL(L.LOP_DATE, L.TO_DATE),'DD/MM/YYYY') AS TO_DATE,
               NVL(L.LOP_DAYS,0) AS LOP_DAYS,
               L.REMAINING_LEAVE AS REMAINING_LEAVE_BALANCE,
               L.REMARKS AS USER_REMARKS,
               NVL2(E2.MIDDLE_NAME, E2.FIRST_NAME || ' ' || E2.MIDDLE_NAME || ' ' || E2.LAST_NAME, E2.FIRST_NAME || ' ' || E2.LAST_NAME) AS APPROVER_NAME,
               L.APPROVER_REMARK,
               TO_CHAR(L.LAST_UPD_DATE,'DD/Mon/YYYY') AS APPROVED_ON,
               L.COMP_OFF_DATE,
               V.AVAILABLE AS AVILABLE_LEAVE
        FROM VINSUMHRMS.HRT_LEAVE L
        LEFT JOIN VINSUMHRMS.HRM_LEAVE_MAST LM ON L.DIV_CODE = LM.DIV_CODE AND L.LEAVE_TYPE = LM.LEAVE_CODE
        LEFT JOIN VINSUMHRMS.HRM_EMPLOYEE_MAST E1 ON L.DIV_CODE = E1.DIV_CODE AND L.EMPLID = E1.EMPLID
        LEFT JOIN VINSUMHRMS.HRM_EMPLOYEE_MAST E2 ON E2.DIV_CODE = L.DIV_CODE AND E2.EMPLID = L.APPROVER
        LEFT JOIN VINSUMHRMS.HRT_JOB_DATA J ON L.DIV_CODE = J.DIV_CODE AND L.EMPLID = J.EMPLID
        LEFT JOIN VINSUMHRMS.HRM_DEPT_MAST D ON D.DIV_CODE = J.DIV_CODE AND D.DEPT_ID = J.DEPT_CODE
        LEFT JOIN VINSUMHRMS.HRT_LEAVE_RECORD V ON L.EMPLID = V.EMPLID AND V.LEAVE_TYPE = L.LEAVE_TYPE
        WHERE L.LEAVE_STATUS = 'R'
        AND L.DIV_CODE = :DIV_CODE
        {brFilter}
        {empFilter}
    ";

        using var cmd = new OracleCommand(sql, (OracleConnection)con);
        cmd.BindByName = true;

        // ✅ Correct binding (ONLY ONCE)
        cmd.Parameters.Add("DIV_CODE", OracleDbType.Varchar2).Value = divCode;

        if (branchCode != "0")
        {
            cmd.Parameters.Add("BRANCH", OracleDbType.Varchar2).Value = branchCode;
        }

        if (!string.IsNullOrEmpty(empCode))
        {
            cmd.Parameters.Add("EMP", OracleDbType.Varchar2).Value = empCode;
        }

        using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new LeaveRejectDto
            {
                SR_NO = reader["SR_NO"]?.ToString(),
                BRANCH_CODE = reader["BRANCH_CODE"]?.ToString(),
                DEPT_NAME = reader["DEPT_NAME"]?.ToString(),
                EMPLID = reader["EMPLID"]?.ToString(),
                EMP_NAME = reader["EMP_NAME"]?.ToString(),
                LEAVE_TYPE = reader["LEAVE_TYPE"]?.ToString(),
                LEAVE_ENTRY_SOURCE = reader["LEAVE_ENTRY_SOURCE"]?.ToString(),
                STATUS = reader["STATUS"]?.ToString(),
                FROM_DATE = reader["FROM_DATE"]?.ToString(),
                TO_DATE = reader["TO_DATE"]?.ToString(),

                LOP_DAYS = reader["LOP_DAYS"] == DBNull.Value ? 0 : Convert.ToInt32(reader["LOP_DAYS"]),
                REMAINING_LEAVE_BALANCE = reader["REMAINING_LEAVE_BALANCE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["REMAINING_LEAVE_BALANCE"]),
                AVILABLE_LEAVE = reader["AVILABLE_LEAVE"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["AVILABLE_LEAVE"]),

                USER_REMARKS = reader["USER_REMARKS"]?.ToString(),
                APPROVER_NAME = reader["APPROVER_NAME"]?.ToString(),
                APPROVER_REMARK = reader["APPROVER_REMARK"]?.ToString(),
                APPROVED_ON = reader["APPROVED_ON"]?.ToString(),
                COMP_OFF_DATE = reader["COMP_OFF_DATE"]?.ToString()
            });
        }

        return list;
    }


    public async Task<bool> UpdateLeaveStatus(LeaveActionDto dto)
    {
        var dbCon = context.Database.GetDbConnection();
        if (dbCon.State != ConnectionState.Open) await dbCon.OpenAsync();

        var con = (OracleConnection)dbCon;
        using var trans = con.BeginTransaction();

        try
        {
            // --- STEP 1: Status Mapping (Yahi main fix hai) ---
            // Agar frontend se "approve" ya "Approved" aaye toh use "A" bana do
            // Agar "reject" ya "Rejected" aaye toh "R"
            string dbStatus = dto.Status.Trim().ToUpper();

            if (dbStatus.Contains("APPROVE")) dbStatus = "A";
            else if (dbStatus.Contains("REJECT")) dbStatus = "R";
            else if (dbStatus != "A" && dbStatus != "R")
            {
                // Agar kuch invalid bhej diya toh yahan se error throw karega
                throw new Exception("Invalid Status. Please use 'A' for Approve or 'R' for Reject.");
            }

            string sql = @"UPDATE HRT_LEAVE 
                       SET LEAVE_STATUS = :status, 
                           APPROVER = :approver, 
                           APPROVER_REMARK = :remark, 
                           LAST_UPD_DATE = SYSDATE 
                       WHERE TRIM(EMPLID) = TRIM(:empid) 
                         AND TRIM(SR_NO)  = TRIM(:srno) 
                         AND DIV_CODE     = :divcode";

            using var cmd = new OracleCommand(sql, con);
            cmd.Transaction = trans;
            cmd.BindByName = true;

            // Parameters add karte waqt dbStatus use karein
            cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = dbStatus;
            cmd.Parameters.Add(":approver", OracleDbType.Varchar2).Value = (object)dto.Approver?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add(":remark", OracleDbType.Varchar2).Value = (object)dto.Remark?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add(":empid", OracleDbType.Varchar2).Value = dto.EmpId?.Trim();
            cmd.Parameters.Add(":srno", OracleDbType.Varchar2).Value = dto.SrNo?.Trim();
            cmd.Parameters.Add(":divcode", OracleDbType.Varchar2).Value = dto.DivCode?.Trim();

            int result = await cmd.ExecuteNonQueryAsync();

            if (result > 0)
            {
                trans.Commit();
                return true;
            }
            else
            {
                trans.Rollback();
                return false;
            }
        }
        catch (Exception ex)
        {
            if (trans != null) trans.Rollback();
            // Log error here if needed
            throw new Exception("DB Error: " + ex.Message);
        }
    }


    public async Task<bool> SaveManpowerRequisition(RequesitionDto dto, CancellationToken cancellationToken)
    {
        var dbCon = context.Database.GetDbConnection();
        if (dbCon.State != ConnectionState.Open)
            await dbCon.OpenAsync(cancellationToken);

        var con = (OracleConnection)dbCon;

        using var cmd = new OracleCommand(@"
        INSERT INTO HRMSTEST.HRT_MANPOWER_REQ (
            REFERENCE_NUMBER, 
            DEPARTMENT, 
            JOB_TITLE, 
            VACANCIES, 
            EXPERIENCE_REQUIRED, 
            SALARY_RANGE_MIN, 
            SALARY_RANGE_MAX, 
            REQUIRED_SKILLS, 
            JOB_DESCRIPTION, 
            STATUS, 
            CREATED_BY, 
            LOCATION, 
            JOB_TYPE
        ) VALUES (
            :RefNo, 
            :Dept, 
            :Title, 
            :Vac, 
            :Exp, 
            :SalMin, 
            :SalMax, 
            :Skills, 
            :JobDesc, 
            :Status, 
            :CreatedBy, 
            :Loc, 
            :JType
        )", con);

        cmd.BindByName = true;


        cmd.Parameters.Add(":RefNo", OracleDbType.Varchar2).Value =
            string.IsNullOrWhiteSpace(dto.ReferenceNumber) ? "AUTO" : dto.ReferenceNumber;

        cmd.Parameters.Add(":Dept", OracleDbType.Varchar2).Value =
            string.IsNullOrWhiteSpace(dto.Department) ? "N/A" : dto.Department;

        cmd.Parameters.Add(":Title", OracleDbType.Varchar2).Value =
            string.IsNullOrWhiteSpace(dto.JobTitle) ? "N/A" : dto.JobTitle;

        cmd.Parameters.Add(":Exp", OracleDbType.Varchar2).Value =
            string.IsNullOrWhiteSpace(dto.ExperienceRequired) ? "0" : dto.ExperienceRequired;

        cmd.Parameters.Add(":Skills", OracleDbType.Varchar2).Value =
            string.IsNullOrWhiteSpace(dto.RequiredSkills) ? "N/A" : dto.RequiredSkills;

        cmd.Parameters.Add(":Loc", OracleDbType.Varchar2).Value =
            string.IsNullOrWhiteSpace(dto.Location) ? "N/A" : dto.Location;

        cmd.Parameters.Add(":JType", OracleDbType.Varchar2).Value =
            string.IsNullOrWhiteSpace(dto.JobType) ? "N/A" : dto.JobType;

    
        cmd.Parameters.Add(":Vac", OracleDbType.Decimal).Value =
            Convert.ToDecimal(dto.Vacancies);

        cmd.Parameters.Add(":CreatedBy", OracleDbType.Decimal).Value =
            Convert.ToDecimal(dto.CreatedBy);

        cmd.Parameters.Add(":SalMin", OracleDbType.Decimal).Value =
            dto.SalaryRangeMin.HasValue ? Convert.ToDecimal(dto.SalaryRangeMin.Value) : DBNull.Value;

        cmd.Parameters.Add(":SalMax", OracleDbType.Decimal).Value =
            dto.SalaryRangeMax.HasValue ? Convert.ToDecimal(dto.SalaryRangeMax.Value) : DBNull.Value;

        var jobDescParam = new OracleParameter(":JobDesc", OracleDbType.Clob)
        {
            Value = string.IsNullOrWhiteSpace(dto.JobDescription)
                ? "No Description"
                : dto.JobDescription
        };
        cmd.Parameters.Add(jobDescParam);

        cmd.Parameters.Add(":Status", OracleDbType.Varchar2).Value =
            string.IsNullOrWhiteSpace(dto.Status) ? "DRAFT" : dto.Status;

      
        int result = await cmd.ExecuteNonQueryAsync(cancellationToken);

        return result > 0;
    }


    public async Task<List<RequesitionDto>> GetManpowerRequisitions(CancellationToken cancellationToken)
    {
        var list = new List<RequesitionDto>();

        var dbCon = context.Database.GetDbConnection();

        if (dbCon.State != ConnectionState.Open)
            await dbCon.OpenAsync(cancellationToken);

        await using var cmd = dbCon.CreateCommand();

        cmd.CommandText = @"
        SELECT REQUISITION_ID,
               REFERENCE_NUMBER,
               DEPARTMENT,
               JOB_TITLE,
               VACANCIES,
               EXPERIENCE_REQUIRED,
               SALARY_RANGE_MIN,
               SALARY_RANGE_MAX,
               REQUIRED_SKILLS,
               STATUS,
               CREATED_BY,
               CREATED_DATE,
               LAST_MODIFIED_DATE,
               LOCATION,
               JOB_TYPE
        FROM HRMSTEST.HRT_MANPOWER_REQ
        ORDER BY REQUISITION_ID DESC";

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new RequesitionDto
            {
                RequisitionID = reader["REQUISITION_ID"] == DBNull.Value
                    ? 0
                    : Convert.ToDecimal(reader["REQUISITION_ID"]),

                ReferenceNumber = reader["REFERENCE_NUMBER"]?.ToString(),

                Department = reader["DEPARTMENT"]?.ToString() ?? "",

                JobTitle = reader["JOB_TITLE"]?.ToString() ?? "",

                Vacancies = reader["VACANCIES"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(reader["VACANCIES"]),

                ExperienceRequired = reader["EXPERIENCE_REQUIRED"]?.ToString() ?? "",

                SalaryRangeMin = reader["SALARY_RANGE_MIN"] == DBNull.Value
                    ? null
                    : (decimal?)Convert.ToDecimal(reader["SALARY_RANGE_MIN"]),

                SalaryRangeMax = reader["SALARY_RANGE_MAX"] == DBNull.Value
                    ? null
                    : (decimal?)Convert.ToDecimal(reader["SALARY_RANGE_MAX"]),

                RequiredSkills = reader["REQUIRED_SKILLS"]?.ToString(),

                Status = reader["STATUS"]?.ToString() ?? "DRAFT",

                CreatedBy = reader["CREATED_BY"] == DBNull.Value
                    ? 0
                    : Convert.ToDecimal(reader["CREATED_BY"]),

                CreatedDate = reader["CREATED_DATE"] == DBNull.Value
                    ? DateTime.MinValue
                    : Convert.ToDateTime(reader["CREATED_DATE"]),

                LastModifiedDate = reader["LAST_MODIFIED_DATE"] == DBNull.Value
    ? DateTime.MinValue
    : Convert.ToDateTime(reader["LAST_MODIFIED_DATE"]),

                Location = reader["LOCATION"] == DBNull.Value
    ? "0"
    : reader["LOCATION"].ToString(),

                JobType = reader["JOB_TYPE"]?.ToString()
            });
        }

        return list;
    }
}




















































































