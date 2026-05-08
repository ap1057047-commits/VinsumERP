using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetEmployeeCountQuery : IRequest<EmployeeCountDto>
    {
        public string BranchCode { get; set; }
    }
}