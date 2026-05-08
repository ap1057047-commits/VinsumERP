using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public class GetStationaryBranchesQueryHandler
    : IRequestHandler<GetStationaryBranchesQuery, List<StationaryBranchDto>>
    {
        private readonly ERPContext _db;

        public GetStationaryBranchesQueryHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<StationaryBranchDto>> Handle(
        GetStationaryBranchesQuery request,
        CancellationToken cancellationToken)
        {
            var sql = @"
            SELECT 
                Branch_Code   AS BranchCode,
                Branch_Name   AS BranchName,
                ISNULL(CONVERT(varchar, DocketStartingCode), '0') AS Prefix
            FROM Branch_Master
            WHERE IsActive = 'Y'
            ORDER BY Branch_Code
        ";
            return await _db.Database
                .SqlQueryRaw<StationaryBranchDto>(sql)
                .ToListAsync(cancellationToken);
        }
    }
}
