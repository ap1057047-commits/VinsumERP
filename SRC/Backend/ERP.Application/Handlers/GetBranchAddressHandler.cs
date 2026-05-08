using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetBranchAddressHandler
    : IRequestHandler<GetBranchAddressQuery, BranchAddressDto>
    {
        private readonly ERPContext _context;

        public GetBranchAddressHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<BranchAddressDto> Handle(
            GetBranchAddressQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.Database
                .SqlQueryRaw<BranchAddressDto>(
                    @"SELECT Branch_Address AS BranchAddress,
                         LATTITUDE+','+LONGITUDE AS LatLong
                  FROM Branch_Master
                  WHERE IsActive='Y' AND Branch_Code={0}",
                    request.BranchCode
                )
                .FirstOrDefaultAsync(cancellationToken);
        }
    }

}
