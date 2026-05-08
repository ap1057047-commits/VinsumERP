using ERP.Application.Queries;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetYearlyZonesHandler
    : IRequestHandler<GetYearlyZonesQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _db;

        public GetYearlyZonesHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<DropdownItemDto>> Handle(
            GetYearlyZonesQuery request,
            CancellationToken ct)
        {
            string sql;

            if (request.BranchType == "CRPRT")
            {
                sql = @"
                SELECT 
                    NEW_ZONE AS [Text],
                    NEW_ZONE AS [Value]
                FROM BRANCH_MASTER
                WHERE NEW_ZONE IS NOT NULL AND ISACTIVE='Y'
                ORDER BY NEW_ZONE";
            }
            else
            {
                sql = @"
                SELECT 
                    NEW_ZONE AS [Text],
                    NEW_ZONE AS [Value]
                FROM BRANCH_MASTER
                WHERE NEW_ZONE IS NOT NULL 
                      AND ISACTIVE='Y'
                      AND BRANCH_CODE = {0}
                ORDER BY NEW_ZONE";
            }

            return await _db.Database
                .SqlQueryRaw<DropdownItemDto>(sql, request.BranchCode)
                .ToListAsync(ct);
        }
    }
}
