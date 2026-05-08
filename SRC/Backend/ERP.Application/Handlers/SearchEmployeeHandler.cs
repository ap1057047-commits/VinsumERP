using ERP.Application.Queries;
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
    public class SearchEmployeeHandler
    : IRequestHandler<SearchEmployeeQuery, List<string>>
    {
        private readonly ERPContext _db;

        public SearchEmployeeHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<string>> Handle(
            SearchEmployeeQuery request,
            CancellationToken ct)
        {
            string sql = $@"
            SELECT CONCAT(EMPLID,' > ',USERNAME)
            FROM EMPLOYEEMASTER
            WHERE ISACTIVE='Y'
              AND (USERNAME LIKE '%{request.Prefix}%'
               OR  EMPLID   LIKE '%{request.Prefix}%')";

            return await _db.Database
                .SqlQueryRaw<string>(sql)
                .ToListAsync(ct);
        }
    }
}
