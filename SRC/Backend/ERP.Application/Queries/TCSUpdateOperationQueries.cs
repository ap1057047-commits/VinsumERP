using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetFullTcsDetailsQuery(TcsDetailsForUpdateRequest request) : IRequest<TcsDetailsForUpdateResponse>;
}
