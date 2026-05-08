using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetSubLedgerListQuery : IRequest<List<SubLedgerItem>>
    {
    }
}
