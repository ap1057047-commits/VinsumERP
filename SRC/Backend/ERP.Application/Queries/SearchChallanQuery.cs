using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class SearchChallanQuery : IRequest<SearchChallanResponseDto>
    {
        public string ChallanNo { get; set; }
        public string BranchCode { get; set; }
        public string UserCode { get; set; }
    }
}
