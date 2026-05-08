using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetCitiesByStateAndCountryQuery(string CountryCode, string StateCode) : IRequest<List<CityDto>>;
}
