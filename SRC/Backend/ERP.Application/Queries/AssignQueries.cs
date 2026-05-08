using MediatR;
using System.Collections.Generic;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetBranchesForAssignQuery : IRequest<List<BranchOption>>
    {
    }

    public class GetEmployeesQuery : IRequest<List<EmployeeOption>>
    {
        public string? Prefix { get; set; }
    }

    public class GetBranchEntriesQuery : IRequest<List<BranchEmployeeOption>>
    {
        public string? Branch { get; set; }
        public string? BranchId { get; set; }
    }

    public class GetDepartmentsQuery : IRequest<List<DepartmentOption>>
    {
    }

    public class GetDepartmentEntriesQuery : IRequest<List<DepartmentEmployeeOption>>
    {
        public string? Department { get; set; }
        public string? DeptId { get; set; }
    }

    public class GetDepartmentEmployeesQuery : IRequest<List<EmployeeOption>>
    {
        public string? Prefix { get; set; }
        public string? DeptId { get; set; }
    }
}
