using MediatR;

namespace ERP.Application.Queries
{
    public record GetSobTargetActualQuery(string Month) : IRequest<List<Dictionary<string, object>>>;
}
