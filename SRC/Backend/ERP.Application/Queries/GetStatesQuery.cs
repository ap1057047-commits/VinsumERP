using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetStatesQuery(string CountryCode) : IRequest<List<StateDto>>;
}
