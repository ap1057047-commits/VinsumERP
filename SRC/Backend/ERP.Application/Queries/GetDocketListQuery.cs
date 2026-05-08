using MediatR;

namespace ERP.Application.Queries
{
    public record GetDocketListQuery(string BookletNo) : IRequest<List<Dictionary<string, object>>>;
}
