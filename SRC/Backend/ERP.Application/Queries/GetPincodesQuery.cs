using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetPincodesQuery(string CityCode): IRequest<List<PincodeDto>>;
}
