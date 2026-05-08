using MediatR;

namespace ERP.Application.Queries
{
    public record GetSobTargetQuery(string Zone) : IRequest<List<Dictionary<string, object>>>;
}
