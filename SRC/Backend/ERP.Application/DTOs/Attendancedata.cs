
namespace ERP.Application.DTOs.HRMS
{
    public class AttendanceReportDto
    {
        public string Zone { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public string AttndDate { get; set; }
        public string InoutTime { get; set; }
        public string InTime { get; set; }
        public string OutTime { get; set; }
        public string InStatus { get; set; }
        public string OutStatus { get; set; }
        public string WorkingHours { get; set; }
        public string AttendanceSource { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }

        //public string Location { get; set; }
    }
}