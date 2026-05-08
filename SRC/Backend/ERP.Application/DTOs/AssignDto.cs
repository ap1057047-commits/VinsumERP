using System.Collections.Generic;

namespace ERP.Application.DTOs
{
    public class BranchEmployeeOption
    {
        public string VAL { get; set; }
        public string TEXT { get; set; }
        public string? BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? UserName { get; set; }
        public string? Descr { get; set; }
        public string? EmplId { get; set; }
    }

    public class DepartmentOption
    {
        public string VAL { get; set; }
        public string TEXT { get; set; }
        public string? DeptId { get; set; }
        public string? Descr { get; set; }
    }

    public class EmployeeOption
    {
        public string? EmplId { get; set; }
        public string? Descr { get; set; }
        public string? UserName { get; set; }
        public string? Branch { get; set; }
    }

    public class DepartmentEmployeeOption
    {
        public string? TransId { get; set; }
        public string? EmplId { get; set; }
        public string? EmployeeName { get; set; }
        public string? Department { get; set; }
        public string? DeptId { get; set; }
        public string? DeptDescr { get; set; }
        public string? UserName { get; set; }
        public string? Descr { get; set; }
        public string? Branch { get; set; }
    }

    public class UserOption
    {
        public string? UserName { get; set; }
        public string? Descr { get; set; }
        public string? EmplId { get; set; }
    }

    public class BranchOptionDto
    {
        public string? VAL { get; set; }
        public string? TEXT { get; set; }
    }

    public class SaveBranchModel
    {
        public string Branch { get; set; }
        public List<string> Employees { get; set; }
    }

    public class SaveDepartmentModel
    {
        public string Department { get; set; }
        public string DepartmentName { get; set; }
        public List<string> Employees { get; set; }
    }

    public class BranchOption
    {
        public string? BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? Value { get; set; }
        public string? Label { get; set; }
    }
}
