using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetPincodesHandler
    : IRequestHandler<GetPincodesQuery, List<PincodeDto>>
    {
        private readonly ERPContext _db;

        public GetPincodesHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<PincodeDto>> Handle(
            GetPincodesQuery r,
            CancellationToken ct)
        {
            return await _db.Database
                .SqlQueryRaw<PincodeDto>(
                    @"SELECT CAST(PinCode AS VARCHAR)
                  FROM PincodeMaster
                  WHERE IsActive = 'Y'
                    AND CityCode = {0}
                  ORDER BY PinCode",
                    r.CityCode)
                .ToListAsync(ct);
        }
    }
}
