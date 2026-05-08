using ERP.Application.DTOs;
using ERP.Domain.Entities.Current;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetBranchesQuery : IRequest<List<BranchMaster>>
    {
        public UserType UserType { get; set; } = UserType.CRPRT;
        public string UserBranch { get; set; } = string.Empty;
    }
}