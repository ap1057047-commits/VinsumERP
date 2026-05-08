using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetStatesHandler
    : IRequestHandler<GetStatesQuery, List<StateDto>>
    {
        private readonly ERPContext _db;

        public GetStatesHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<StateDto>> Handle(
            GetStatesQuery r,
            CancellationToken ct)
        {
            return await _db.Database
                .SqlQueryRaw<StateDto>(
                    @"SELECT StateCode, StateName
                  FROM StateMaster
                  WHERE IsActive = 'Y'
                    AND CountryCode = {0}
                  ORDER BY StateName",
                    r.CountryCode)
                .ToListAsync(ct);
        }
    }
}
