using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetAccountNaturesQuery : IRequest<List<AccountNatureDto>>
    {
        // Empty query - no parameters needed
    }
}
