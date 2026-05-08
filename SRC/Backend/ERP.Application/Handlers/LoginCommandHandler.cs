using Azure.Core;
using DocumentFormat.OpenXml.Spreadsheet;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ERP.Application.Handlers;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly ERPContext _context;
    private readonly OracleDbContext _oracleContext;
    private readonly IConfiguration _configuration;

    public LoginCommandHandler(ERPContext context, OracleDbContext oracleContext, IConfiguration configuration)
    {
        _context = context;
        _oracleContext = oracleContext;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var response = new AuthResponseDto();

        // 1. Primary User Data Fetch (SQL Injection Safe)
        string mainQuery = @"
            SELECT DISTINCT 
                E.Password AS Password, 
                E.PasswordEnc AS PasswordEnc, 
                E.UserCode AS UserCode, 
                E.UserName AS UserName, 
                E.Branch AS Branch, 
                E.Department AS Department, 
                E.EmailID AS EmailID, 
                E.Reporting_Mgr AS ReportingMgr, 
                E.EMPLID AS Emplid, 
                E.UserType AS UserType,
                BM.DA AS Da 
            FROM 
                EmployeeMaster E 
                LEFT JOIN BRANCH_MASTER BM ON(E.branch=BM.Branch_code)
            WHERE 
                (E.IsActive='Y' OR E.IsActive='A' OR E.IsActive='1') 
                AND (UPPER(E.UserCode)=UPPER(@UserCode) OR UPPER(E.EMPLID)=UPPER(@UserCode))"; // Multi-ID support

        var parameters = new[]
        {
            new SqlParameter("@UserCode", request.Username)
        };

        var userDetails = await _context.Database
            .SqlQueryRaw<EmployeeLoginDetailsDto>(mainQuery, parameters)
            .FirstOrDefaultAsync(cancellationToken);

        bool authenticatedViaSql = false;
        if (userDetails != null)
        {
            if (userDetails.Password == request.Password || 
                (userDetails.PasswordEnc != null && VerifyPassword(request.Password, userDetails.PasswordEnc)))
            {
                authenticatedViaSql = true;
                response.IsAuthenticated = true;
            }
        }

        // 2. Fallback Authentication via Oracle if SQL fails
        if (!authenticatedViaSql)
        {
            try
            {
                await using var oracleCon = _oracleContext.Database.GetDbConnection();
                if (oracleCon.State != ConnectionState.Open) await oracleCon.OpenAsync(cancellationToken);

                await using var oracleCmd = oracleCon.CreateCommand();
                // We fetch details AND check password in one go if possible, or fetch then check.
                // Assuming PASS_WORD or similar. Using the user's base query.
                oracleCmd.CommandText = @"
                    SELECT 
                        U.USER_NAME,
                        B.BRANCH_NAME AS branchType,
                        D.DEPT_NAME AS department,
                        U.USER_CODE AS Emplid,
                        U.HRMS_ADMIN_FLAG AS AdminFlag,
                        U.EMAIL_ID AS EmailID,
                        EM.IMG_PATH
                    FROM CM_LOGIN_DTL U
                    LEFT JOIN CM_BRANCH B ON U.BRNC_CODE = B.BRANCH_CODE
                    LEFT JOIN HRM_DEPT_MAST D ON U.DEPT_CODE = D.DEPT_CODE 
                    LEFT JOIN HRM_EMPLOYEE_MAST EM ON U.USER_CODE = EM.EMPLID 
                    WHERE (UPPER(U.USER_CODE) = UPPER(:UserCode) OR UPPER(EM.EMPLID) = UPPER(:UserCode))
                      AND U.USER_PASSWORD = :Password 
                      AND (U.USER_ACTIVE = 'Y' OR U.USER_ACTIVE = 'A' OR U.USER_ACTIVE = '1')";

                var oracleUserCodeParam = new OracleParameter("UserCode", request.Username);
                var oraclePassParam = new OracleParameter("Password", request.Password);
                oracleCmd.Parameters.Add(oracleUserCodeParam);
                oracleCmd.Parameters.Add(oraclePassParam);

                await using var reader = await oracleCmd.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    response.IsAuthenticated = true;
                    response.UserCode = request.Username;
                    response.UserName = reader["USER_NAME"]?.ToString();
                    response.BranchType = reader["branchType"]?.ToString();
                    response.Department = reader["department"]?.ToString();
                    response.Emplid = reader["Emplid"]?.ToString();
                    response.EmailID = reader["EmailID"]?.ToString();
                    response.ImgPath = reader["IMG_PATH"]?.ToString();
                    
                    // Set UserType based on AdminFlag
                    string adminFlag = reader["AdminFlag"]?.ToString();
                    response.UserType = adminFlag == "Y" ? "ADMIN" : "USER";
                    
                    // Mock financial year for session consistency
                    response.FinancialYear = DateTime.Now.Year;
                    response.FinancialYearStartDate = new DateTime(DateTime.Now.Year, 4, 1).ToString("dd-MMM-yyyy");
                    response.FinancialYearEndDate = new DateTime(DateTime.Now.Year + 1, 3, 31).ToString("dd-MMM-yyyy");
                }
                else
                {
                    response.BranchType = "INVALID_CREDENTIALS";
                    response.IsAuthenticated = false;
                    return response;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Oracle Auth Error: {ex.Message}");
                response.BranchType = "ORACLE_CONNECTION_FAILURE: " + (ex.InnerException?.Message ?? ex.Message);
                response.IsAuthenticated = false;
                return response;
            }
        }
        else
        {
            // Already authenticated via SQL, populate other details
            response.UserCode = userDetails.UserCode;
            response.UserName = userDetails.UserName;
            response.Branch = userDetails.Branch;
            response.Department = userDetails.Department;
            response.EmailID = userDetails.EmailID;
            response.ReportingMgr = userDetails.ReportingMgr;
            response.Emplid = userDetails.Emplid;
            response.UserType = userDetails.UserType;
            response.FinancialYear = userDetails.FinancialYear ?? DateTime.Now.Year;
            response.FinancialYearStartDate = userDetails.YearStartDate != default ? userDetails.YearStartDate.ToString("dd-MMM-yyyy") : new DateTime(DateTime.Now.Year, 4, 1).ToString("dd-MMM-yyyy");
            response.FinancialYearEndDate = userDetails.YearEndDate != default ? userDetails.YearEndDate.ToString("dd-MMM-yyyy") : new DateTime(DateTime.Now.Year + 1, 3, 31).ToString("dd-MMM-yyyy");

            // Fetch additional details from Oracle as before
            try
            {
                await using var oracleCon = _oracleContext.Database.GetDbConnection();
                if (oracleCon.State != ConnectionState.Open) await oracleCon.OpenAsync(cancellationToken);
                
                await using var oracleCmd = oracleCon.CreateCommand();
                oracleCmd.CommandText = @"
                    SELECT 
                        U.USER_NAME,
                        B.BRANCH_NAME AS branchType,
                        D.DEPT_NAME AS department,
                        U.HRMS_ADMIN_FLAG AS AdminFlag,
                        EM.IMG_PATH
                    FROM CM_LOGIN_DTL U
                    LEFT JOIN CM_BRANCH B ON U.BRNC_CODE = B.BRANCH_CODE
                    LEFT JOIN HRM_DEPT_MAST D ON U.DEPT_CODE = D.DEPT_CODE 
                    LEFT JOIN HRM_EMPLOYEE_MAST EM ON U.USER_CODE = EM.EMPLID
                    WHERE U.USER_CODE = :UserCode";

                oracleCmd.Parameters.Add(new OracleParameter("UserCode", userDetails.UserCode));

                await using var reader = await oracleCmd.ExecuteReaderAsync(cancellationToken);
                if (await reader.ReadAsync(cancellationToken))
                {
                    response.BranchType = reader["branchType"]?.ToString() ?? response.BranchType;
                    response.Department = reader["department"]?.ToString() ?? response.Department;
                    response.UserName = reader["USER_NAME"]?.ToString() ?? response.UserName;
                    response.ImgPath = reader["IMG_PATH"]?.ToString() ?? response.ImgPath;
                    
                    // Update UserType if SQL didn't provide a strong one
                    string adminFlag = reader["AdminFlag"]?.ToString();
                    if (adminFlag == "Y") response.UserType = "ADMIN";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Oracle Detail Fetch Error: {ex.Message}");
            }
        }

        // Determine Default Password Status
        response.IsDefaultPassword = (request.Password == "12345");

        // Permissive Branch Labeling
        if (string.IsNullOrEmpty(response.BranchType))
        {
            response.BranchType = response.UserType == "ADMIN" ? "HR ACCESS" : "PORTAL USER";
        }

        response.AccessToken = GenerateJwtTokenFromResponse(response);
        response.RefreshToken = GenerateRefreshToken();
        response.ExpiresAt = DateTime.UtcNow.AddHours(1);

        response.User = new UserDto
        {
            BranchType = response.BranchType,
            Email = response.EmailID ?? "",
            Id = response.Emplid ?? response.UserCode,
            Role = response.UserType ?? "USER",
            Username = response.UserName ?? "",
            Department = response.Department ?? "",
            ProfileImage = !string.IsNullOrEmpty(response.ImgPath) 
                ? $"http://rapi.vinsumaxpress.com/{response.ImgPath.Replace("\\", "/")}" 
                : null
        };
        return response;
    }

    private bool VerifyPassword(string password, string passwordHash)
    {
        // In a real application, you would use proper password hashing
        // For demo purposes, we'll use a simple hash
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        var hashedPassword = Convert.ToBase64String(hashedBytes);
        return hashedPassword == passwordHash;
    }

    private string GenerateJwtToken(EmployeeLoginDetailsDto user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "YourSuperSecretKeyHere"));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserCode?.ToString() ?? "0"),
            new(ClaimTypes.Name, user.UserName ?? ""),
            new(ClaimTypes.Email, user.EmailID ?? ""),
            new(ClaimTypes.Role, user.UserType ?? "USER")
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "ERPApp",
            audience: _configuration["Jwt:Audience"] ?? "ERPApp",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateJwtTokenFromResponse(AuthResponseDto response)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "YourSuperSecretKeyHere"));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, (response.Emplid ?? response.UserCode)?.ToString() ?? "0"),
            new(ClaimTypes.Name, response.UserName ?? ""),
            new(ClaimTypes.Email, response.EmailID ?? ""),
            new(ClaimTypes.Role, response.UserType ?? "USER")
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "ERPApp",
            audience: _configuration["Jwt:Audience"] ?? "ERPApp",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    //private AuthorizationDto GetAuthorizationForUser(Guid userId, Guid branchId, Guid menuId, ICollection<AuthorizationPolicy> policies)
    //{
    //    var policy = policies.FirstOrDefault(p => p.UserId == userId && p.BranchId == branchId && p.MenuId == menuId);

    //    return new AuthorizationDto
    //    {
    //        CanCreate = policy?.CanCreate ?? false,
    //        CanRead = policy?.CanRead ?? false,
    //        CanUpdate = policy?.CanUpdate ?? false,
    //        CanDelete = policy?.CanDelete ?? false
    //    };
    //}
}
