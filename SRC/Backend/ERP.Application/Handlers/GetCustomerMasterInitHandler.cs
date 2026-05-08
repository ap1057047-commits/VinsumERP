using ERP.Application.DTOs;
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
    public class GetCustomerMasterInitHandler : IRequestHandler<GetCustomerMasterInitQuery, CustomerMasterInitDto>
    {
        private readonly ERPContext _db;

        public GetCustomerMasterInitHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<CustomerMasterInitDto> Handle(GetCustomerMasterInitQuery r, CancellationToken ct)
        {
            var dto = new CustomerMasterInitDto();

            dto.Branches = await _db.Database
                .SqlQueryRaw<BranchDropDownDto>(
                    @"SELECT BRANCH_CODE AS BranchCode,
                     BRANCH_NAME AS BranchName
              FROM BRANCH_MASTER
              WHERE ISACTIVE='Y'
              ORDER BY BRANCH_CODE")
                .ToListAsync(ct);

            dto.Customers = await _db.Database
                .SqlQueryRaw<CustomerOptionDto>(
                    @"SELECT CAST(CUSTOMER_CODE AS VARCHAR) AS CustomerCode,
                     CUSTOMER_NAME AS CustomerName
              FROM CUSTOMER
              WHERE ISACTIVE='Y'
              ORDER BY CUSTOMER_NAME")
                .ToListAsync(ct);

            dto.Countries = await _db.Database
                .SqlQueryRaw<CountryDto>(
                    @"SELECT CountryCode, CountryName
              FROM Country_Master
              WHERE IsActive='Y'
              ORDER BY CountryName")
                .ToListAsync(ct);

            return dto;
        }
    }
}
