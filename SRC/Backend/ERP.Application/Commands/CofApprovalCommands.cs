using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class ApproveCofCommand : IRequest<CofApprovalResponse>
    {
        public string? CofNo { get; set; }
        public string? UserCode { get; set; }
    }

    public class RejectCofCommand : IRequest<CofRejectResponse>
    {
        public string? CofNo { get; set; }
        public string? UserCode { get; set; }
    }
}
