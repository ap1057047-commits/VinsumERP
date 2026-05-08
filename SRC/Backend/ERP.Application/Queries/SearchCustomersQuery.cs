using MediatR;

namespace ERP.Application.Queries
{
    public record SearchCustomersQuery(string Prefix, string BranchTypeAndBranch) : IRequest<List<string>>;
}
