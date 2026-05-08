using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetConsignorQueryHandler : IRequestHandler<GetConsignorQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _context;

        public GetConsignorQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<DropdownItemDto>> Handle(GetConsignorQuery request, CancellationToken cancellationToken)
        {
            string sqlQuery = $@"
            SELECT 
                CONCAT(isnull(CUSTOMER_CODE,0), '>', isnull(ADDRESS,''), ',', isnull(CITY,''), ',', isnull(STATE,''), ',', isnull(PIN_code,0), '>', isnull(Landline_no1,0), '>', isnull(MOBILE_NO1,0), '>', isnull(E_MAIL1,'') ,'>', isnull(CFT,10),'>',ISNULL(PAN_NUMBER,''),'>',ISNULL(GSTIN,''),'>',
                CONCAT(CUSTOMER_NAME,CASE WHEN FirstSufix IS NOT NULL THEN ' ('+FirstSufix+', '+SecondSufix+' ) ' ELSE '' END,'' )) AS Value,
                CONCAT(CUSTOMER_NAME,CASE WHEN FirstSufix IS NOT NULL THEN ' ('+FirstSufix+', '+SecondSufix+' ) ' ELSE '' END ,' : ', isnull(CUSTOMER_CODE,0)) AS Text
            FROM CUSTOMER c
            WHERE 
                IsActive='Y' 
                AND LEN(ISNULL(C.GSTIN,''))>=15 
                AND BRANCH='{request.BranchCode}'
            ORDER BY 2";

            var consignors = await _context.Database
                .SqlQueryRaw<DropdownItemDto>(sqlQuery)
                .ToListAsync(cancellationToken);

            return consignors;
        }
    }
}
