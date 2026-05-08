using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class AuthResponseDto
    {
        public string? UserCode { get; set; }
        public string? UserName { get; set; }
        public string? Branch { get; set; }
        public string? Department { get; set; }
        public string? EmailID { get; set; }
        public string? ReportingMgr { get; set; }
        public string? Emplid { get; set; }
        public string UserType { get; set; }
        public int? FinancialYear { get; set; }
        public string? FinancialYearStartDate { get; set; }
        public string? FinancialYearEndDate { get; set; }

        public bool? IsAuthenticated { get; set; } = false;

        public bool? IsDefaultPassword { get; set; }

        public bool? IsBirthdayToday { get; set; }

        public string? BranchType { get; set; }

        public bool? RequiresPasswordChange => IsDefaultPassword;

        public string? AccessToken { get; set; } = string.Empty;
        public string? RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public string? ImgPath { get; set; }
        public UserDto User { get; set; } = null!;
    }

    public class EmployeeLoginDetailsDto
    {
        public string? Password { get; set; }
        public string? PasswordEnc { get; set; }
        public string? UserCode { get; set; }
        public string? UserName { get; set; }
        public string? Branch { get; set; }
        public string? Department { get; set; }
        public string? EmailID { get; set; }
        public string? ReportingMgr { get; set; }
        public string? Emplid { get; set; }
        public string? UserType { get; set; }
        public int? FinancialYear { get; set; }
        public DateTime YearStartDate { get; set; }
        public DateTime YearEndDate { get; set; }
        public string? Da { get; set; }
        public string? ImgPath { get; set; }
    }

    public class CountResultDto
    {
        public int BdayCount { get; set; }
    }
}
