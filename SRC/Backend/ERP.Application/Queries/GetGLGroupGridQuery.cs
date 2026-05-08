using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetGLGroupGridQuery(string Nature, string Schedule) : IRequest<List<GLGroupGridDto>>;
}
