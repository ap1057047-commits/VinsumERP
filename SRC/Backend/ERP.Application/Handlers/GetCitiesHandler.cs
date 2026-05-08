using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    using ERP.Application.DTOs;
    using ERP.Application.Queries;
    using ERP.Application.DTOs;
    using ERP.Infrastructure.Data;
    using MediatR;
    using Microsoft.EntityFrameworkCore;

    public class GetCitiesHandler : IRequestHandler<GetCitiesQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _db;

        public GetCitiesHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<DropdownItemDto>> Handle(GetCitiesQuery request, CancellationToken ct)
        {
            string sql = @$"
            SELECT DISTINCT
              C.CITYCODE + '|' + C.CITYNAME + '|' + CAST(P.PINCODE AS VARCHAR) AS [Value],
              C.CITYNAME + '  >  ' + CAST(P.PINCODE AS VARCHAR) AS [Text]
            FROM CITYMASTER C
            JOIN PINCODEMASTER P ON C.CITYCODE = P.CITYCODE
            WHERE C.ISACTIVE='Y'
              AND C.COUNTRYCODE='IND'
              AND C.STATECODE = {{0}}
            ORDER BY 2";

            return await _db.Database
                .SqlQueryRaw<DropdownItemDto>(sql, request.State)
                .ToListAsync(ct);
        }
    }
}
