using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    internal class GetPinCodeQueryHandler : IRequestHandler<GetPinCodeQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _context;

        public GetPinCodeQueryHandler(ERPContext context)
        {
            _context = context;
        }


        public async Task<List<DropdownItemDto>> Handle(GetPinCodeQuery request, CancellationToken cancellationToken)
        {
            string sqlQuery = $@"
                SELECT 
                    CONVERT(VARCHAR,PINCODE) + '>' +AREANAME AS Value, 
                    CONVERT(VARCHAR,PINCODE) + '>' +AREANAME+'>'+ODA_LOCATION AS Text
                FROM PINCODEMASTER 
                WHERE 
                    ISACTIVE='Y' 
                    AND DELIVERYBRANCHCODE='{request.DeliveryBranchCode}'";

            var pinCodes = await _context.Database
                .SqlQueryRaw<DropdownItemDto>(sqlQuery)
                .ToListAsync(cancellationToken);

            return pinCodes;
        }
    }
}
