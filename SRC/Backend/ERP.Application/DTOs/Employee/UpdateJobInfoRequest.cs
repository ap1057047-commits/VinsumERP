using System;

namespace ERP.Application.DTOs.Employee
{
    public class UpdateJobInfoRequest
    {
        public string EmplId { get; set; }
        public int? DivCode { get; set; }
        public string UpdatedBy { get; set; }

        public string BranchCode { get; set; }
        public string CatCode { get; set; }
        public string DeptCode { get; set; }
        public string JobFunctionId { get; set; }
        public string RoleId { get; set; }
        public string ShiftId { get; set; }
        
        // Optional: Effective Date is usually SYSDATE, but if passed:
        // public DateTime? EffectiveDate { get; set; }
    }
}
