using System;

namespace ERP.Application.AttendanceReportHRMS
{
    public class BusinessUnitDto
    {
        public string UnitId { get; set; }
        public string UnitName { get; set; }
    }

    public class ZoneDto
    {
        public string BranchCode { get; set; } // Renamed from BRANCH_CODE
        public string BranchName { get; set; } // Renamed from BRANCH
    }

    public class BranchDto
    {
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
    }

    public class AttendanceReportDto
    {
        public string IndentNo { get; set; }
        public string IndentDt { get; set; }
        public string SupName { get; set; }
        public string InvNo { get; set; }
        public string InvDate { get; set; }
        public string SkuCode { get; set; }
        public string SkuDesc { get; set; }
        public string SkuPkgs { get; set; }
        public string SkuQnty { get; set; }
        public string GrnNo { get; set; }
        public string RackCode { get; set; }
        public string Doc541No { get; set; }
        public string RegisNo { get; set; }
    }
}
