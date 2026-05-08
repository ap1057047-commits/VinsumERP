using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetCofApprovalEntryQuery : IRequest<CofApprovalEntryResponse>
    {
        public string? CofNo { get; set; }
        public string? UserCode { get; set; }
    }
}
