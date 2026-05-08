using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{

    public record GetDepartmentDiscussionDetailsQuery(string Dept) : IRequest<DynamicTableResponse>;
}
