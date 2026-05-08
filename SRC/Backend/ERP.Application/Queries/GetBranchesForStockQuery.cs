using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetBranchesForStockQuery : IRequest<List<BranchOption>>
    {
    }
}