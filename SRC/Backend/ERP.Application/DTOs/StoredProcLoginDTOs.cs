using System.ComponentModel.DataAnnotations;

namespace ERP.Application.DTOs;

public class StoredProcLoginRequest
{
    [Required]
    public string EmpCode { get; set; } = string.Empty;
    
    [Required]
    public string Password { get; set; } = string.Empty;
}

public class StoredProcLoginResponse
{
    public string UserCode { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string EmplId { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string BranchCode { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public string ReportingManager { get; set; } = string.Empty;
    public string IsActive { get; set; } = string.Empty;
    public string FinancialYear { get; set; } = string.Empty;
    public DateTime? YearStartDate { get; set; }
    public DateTime? YearEndDate { get; set; }
    public string DA { get; set; } = string.Empty;
    public string DefaultPassword { get; set; } = string.Empty;
    public string BirthdayAlert { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
