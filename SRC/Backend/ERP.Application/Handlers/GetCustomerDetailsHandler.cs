using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetCustomerDetailsHandler : IRequestHandler<GetCustomerDetailsQuery, CustomerDetailDto>
    {
        private readonly ERPContext _db;

        public GetCustomerDetailsHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<CustomerDetailDto> Handle(GetCustomerDetailsQuery request, CancellationToken cancellationToken)
        {
            var sql = @"
            SELECT
                CUSTOMER_CODE        AS CustomerCode,
                CUSTOMER_NAME        AS CustomerName,
                TYPE                 AS Type,
                PAN_NUMBER           AS PanNumber,
                GSTIN                AS GstNumber,
                ADDRESS              AS Address,
                COUNTRY              AS Country,
                STATE                AS State,
                CITY                 AS City,
                PIN_CODE             AS PinCode,
                E_MAIL1              AS Email,
                MOBILE_NO1           AS MobileNo,
                IsActive             AS IsActive,
                Modified_By          AS ModifiedBy,
                Modified_On          AS ModifiedOn
            FROM Customer
            WHERE CUSTOMER_CODE = {0}
              AND BRANCH = {1}";

            var data = await _db.Database
                .SqlQueryRaw<CustomerDetailDto>(
                    sql,
                    request.CustomerCode,
                    request.BranchCode)
                .FirstOrDefaultAsync(cancellationToken);

            return data ?? throw new Exception("Customer not found!");
        }
    }
}
