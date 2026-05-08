using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetGLGroupCodesQuery(string Nature, string Schedule) : IRequest<GLGroupCodeResponse>;
}
