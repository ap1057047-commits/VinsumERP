using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetGLScheduleQuery(string Nature) : IRequest<List<DropdownOptionDto>>;
}
