using MediatR;

namespace ERP.Application.Queries
{
    public record SearchCostCodeQuery(string Prefix) : IRequest<List<string>>;
}
