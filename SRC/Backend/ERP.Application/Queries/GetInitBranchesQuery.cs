using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetInitBranchesQuery : IRequest<List<BranchesDto>>
    {
        public string UserType { get; set; }
        public string UserCode { get; set; }
        public string CurrentBranchCode { get; set; }
    }
}
