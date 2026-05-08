using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class SaveBranchCommand : IRequest<string>
    {
        public string? Branch { get; set; }
        public string? BranchId { get; set; }
        public System.Collections.Generic.List<string>? Employees { get; set; }
    }

    public class SaveDepartmentCommand : IRequest<string>
    {
        public string? Department { get; set; }
        public string? DepartmentName { get; set; }
        public string? DeptId { get; set; }
        public System.Collections.Generic.List<string>? Employees { get; set; }
    }
}
