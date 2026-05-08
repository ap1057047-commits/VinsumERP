using MediatR;

namespace ERP.Application.Queries
{
    public record GetDepartmentDashboardQuery() : IRequest<List<string>>;
}
