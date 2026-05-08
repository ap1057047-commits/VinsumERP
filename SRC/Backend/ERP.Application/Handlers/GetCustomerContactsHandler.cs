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
    public class GetCustomerContactsHandler
    : IRequestHandler<GetCustomerContactsQuery, List<CustomerContactDto>>
    {
        private readonly ERPContext _dbContext;

        public GetCustomerContactsHandler(ERPContext dbContext) => _dbContext = dbContext;

        public async Task<List<CustomerContactDto>> Handle(GetCustomerContactsQuery request, CancellationToken ct)
        {
            const string sql = @"
                SELECT NAME,DESIGNATION,SITTING_CITY,SITTING_ADDRESS,EMAIL,
                       MOBILE_NO,REMARKS, SRNO,'N' AS NEWLINE
                FROM CUSTOMER_CONTACT_INFO
                WHERE CUSTOMER_CODE = @CustomerCode

                UNION

                SELECT '' AS NAME,'' AS DESIGNATION,'' AS SITTING_CITY,'' AS SITTING_ADDRESS,
                       '' AS EMAIL,'' AS MOBILE_NO,'' AS REMARKS,
                       9999999 AS SRNO,'Y' AS NEWLINE
                ORDER BY SRNO";

            var param = new SqlParameter("@CustomerCode", request.CustomerCode);

            var list = await _dbContext.Database
                .SqlQueryRaw<CustomerContactDto>(sql, param)
                .ToListAsync(ct);

            foreach (var row in list)
            {
                if (row.NEWLINE != "Y" &&
                    !string.IsNullOrWhiteSpace(row.MOBILE_NO) &&
                    row.MOBILE_NO.Length == 10)
                {
                    row.MOBILE_NO =
                        row.MOBILE_NO[..2] + "******" + row.MOBILE_NO[^2..];
                }
            }

            return list;
        }
    }

}
