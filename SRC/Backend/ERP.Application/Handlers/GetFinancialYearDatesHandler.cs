using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetFinancialYearDatesHandler
    : IRequestHandler<GetFinancialYearDatesQuery, object>
    {
        private readonly ERPContext _db;

        public GetFinancialYearDatesHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<object> Handle(GetFinancialYearDatesQuery request, CancellationToken ct)
        {
            if (request.FinancialYear == null)
            {
                string listSql = @"
                SELECT 
                    CAST(FINANCIAL_YEAR AS varchar(10)) AS [Value],
                    LEFT(CAST(FINANCIAL_YEAR AS varchar(10)),2)
                    + '-' +
                    RIGHT(CAST(FINANCIAL_YEAR AS varchar(10)),2) AS [Display]
                FROM fin_gl_periods
                WHERE YEAR_STATUS = 'Open'
                ORDER BY FINANCIAL_YEAR DESC";

                var list = await _db.Database
                    .SqlQueryRaw<FYListDto>(listSql)
                    .ToListAsync(ct);

                return list;
            }

            string dateSql = @"
            SELECT 
                YEAR_START_DATE AS [FromDate],
                YEAR_END_DATE   AS [ToDate]
            FROM fin_gl_periods
            WHERE FINANCIAL_YEAR = @year";

            var dto = await _db.Database.SqlQueryRaw<FYDateDto>(
                dateSql,
                new SqlParameter("@year", request.FinancialYear.Value)
            ).FirstOrDefaultAsync(ct);

            if (dto == null)
            {
                return new
                {
                    fromDate = "",
                    toDate = ""
                };
            }

            return new
            {
                fromDate = dto.FromDate.ToString("yyyy-MM-dd"),
                toDate = dto.ToDate.ToString("yyyy-MM-dd")
            };
        }
    }
}
