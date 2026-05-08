using System;

namespace ERP.Application.DTOs
{
    public class ResignationInfoDto
    {
        public string BusinessUnit { get; set; }
        public string BusinessUnitId { get; set; }
        public string Department { get; set; }
        public string DepartmentId { get; set; }
        public string ManagerName { get; set; }
        public string ManagerId { get; set; }
        public string Position { get; set; }
        public string EmployeeName { get; set; }
        public string JoinDate { get; set; }
        public string PersonalEmail { get; set; }
        
        // Approval Status
        public bool HodApprove { get; set; }
        public bool HodReject { get; set; }
        public bool HrApprove { get; set; }
        public bool HrReject { get; set; }
    }

    public class ResignationSubmitDto
    {
        public int NoticePeriod { get; set; }
        public string ResignType { get; set; }
        public DateTime ResignDate { get; set; }
        public DateTime LastWorkingDate { get; set; }
        public string Reason { get; set; }
        public string Suggestion { get; set; }
        public string Otp { get; set; }
        public string EmailId { get; set; }
    }

    public class VerifyEmailOtpDto
    {
        public string EmailId { get; set; }
    }
}
