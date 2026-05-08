using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetConsigneeQueryHandler : IRequestHandler<GetConsigneeQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _context;

        public GetConsigneeQueryHandler(ERPContext context)
        {
            _context = context;
        }
        public async Task<List<DropdownItemDto>> Handle(GetConsigneeQuery request, CancellationToken cancellationToken)
        {
            string sqlQuery = $@"
            SELECT 
                CONCAT(isnull(CUSTOMER_CODE,0), '>', isnull(ADDRESS,''), ',', isnull(CITY,''), ',', isnull(STATE,''), ',', isnull(PIN_code,0), '>', isnull(Landline_no1,0), '>', isnull(MOBILE_NO1,0), '>', isnull(E_MAIL1,'') ,'>', isnull(CFT,10),'>',ISNULL(PAN_NUMBER,''),'>',ISNULL(GSTIN,''),'>',
                CONCAT(CUSTOMER_NAME,CASE WHEN FirstSufix IS NOT NULL THEN ' ('+FirstSufix+', '+SecondSufix+' ) ' ELSE '' END,'' )) AS Value,
                CONCAT(CUSTOMER_NAME,CASE WHEN FirstSufix IS NOT NULL THEN ' ('+FirstSufix+', '+SecondSufix+' ) ' ELSE '' END , ' : ', isnull(CUSTOMER_CODE,0)) AS Text
            FROM CUSTOMER c
            WHERE 
                IsActive='Y' 
                AND CUSTOMER_cODE<>103296 
                AND LEN(ISNULL(C.GSTIN,''))>=15 
                AND BRANCH='{request.DeliveryBranchCode}' ";

            if (request.PaymentBasisCode == "PAID" || request.PaymentBasisCode == "FOD")
            {
                sqlQuery += " AND customer_name NOT LIKE 'axpr%' ";
            }

            sqlQuery += " ORDER BY 2";

            var consignees = await _context.Database
                .SqlQueryRaw<DropdownItemDto>(sqlQuery)
                .ToListAsync(cancellationToken);

            return consignees;
        }
    }
}
