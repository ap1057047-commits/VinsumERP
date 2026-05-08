using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetBranchInitQuery : IRequest<DocketEntryInitResponse>
    {
        public string BranchCode { get; set; }
    }
}
