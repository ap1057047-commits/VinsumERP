using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetFleetxByBranchHandler
    : IRequestHandler<GetFleetxByBranchQuery, List<FleetxAddressBookDto>>
    {
        private readonly ERPContext _context;

        public GetFleetxByBranchHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<FleetxAddressBookDto>> Handle(
            GetFleetxByBranchQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.Database
                .SqlQueryRaw<FleetxAddressBookDto>(
                    @"SELECT BRANCH_CODE,ADDRESS,ADRESSBOOK_TYPE,ADRESSBOOK_CAT,
                         LATTITUDE,LONGITUDE,RADIUS,ACTIVE_STATUS,
                         CREATED_BY,FORMAT(CREATED_ON,'dd-MMM-yyyy') CREATED_ON,
                         MODIFIED_BY,FORMAT(MODIFIED_ON,'dd-MMM-yyyy') MODIFIED_ON
                  FROM mast_AddressBook_Fleetx
                  WHERE BRANCH_CODE={0}",
                    request.BranchCode
                )
                .ToListAsync(cancellationToken);
        }
    }
}
