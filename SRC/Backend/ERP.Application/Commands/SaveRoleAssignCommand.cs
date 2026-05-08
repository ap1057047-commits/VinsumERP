using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SaveRoleAssignCommand : IRequest<ApiResponseDto<object>>
    {
        public string RoleId { get; set; }
        public List<string> MenuIds { get; set; } = new();
        public string UserCode { get; set; }
    }
}
