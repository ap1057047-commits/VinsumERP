namespace ERP.Application.DTOs
{
    public class AbsenceMasterDto
    {
        public int LeaveId { get; set; }
        public int UnitId { get; set; } // BUSINESS_UNIT
        public string? UnitName { get; set; }
        public int DivCode { get; set; }
        public string? LeaveCode { get; set; }
        public string? LeaveName { get; set; }
        public string? LeaveMode { get; set; } // Leave For
        public string? LeaveCalc { get; set; } // Leave Calculate
        public decimal LeaveDays { get; set; }
        public string? Valid { get; set; }
        public string? UserName { get; set; }
        public string? AudDate { get; set; }
        public string? LastUserName { get; set; }
        public string? LastAudDate { get; set; }
    }
}
