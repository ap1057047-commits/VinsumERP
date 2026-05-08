using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetCitiesByStateAndCountryHandler : IRequestHandler<GetCitiesByStateAndCountryQuery, List<CityDto>>
    {
        private readonly ERPContext _db;

        public GetCitiesByStateAndCountryHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<CityDto>> Handle(
            GetCitiesByStateAndCountryQuery r,
            CancellationToken ct)
        {
            return await _db.Database
                .SqlQueryRaw<CityDto>(
                    @"SELECT CityCode, CityName
                  FROM CityMaster
                  WHERE IsActive = 'Y'
                    AND CountryCode = {0}
                    AND StateCode = {1}
                  ORDER BY CityName",
                    r.CountryCode,
                    r.StateCode)
                .ToListAsync(ct);
        }
    }

}
