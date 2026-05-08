using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class TCSDispatchHandler : IRequestHandler<GetTCSDetailsCommand, List<ShowTCSDetailResponse>>
    {
        private readonly ERPContext _context;

        public TCSDispatchHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<ShowTCSDetailResponse>> Handle(GetTCSDetailsCommand request, CancellationToken ct)
        {
            try
            {

                string query = @"SELECT TCS.TCS_No TCSNumber,convert(varchar, TCS.Date,106) AS TCSDate, TCS.vendor_name VendorName, TCS.vehicle_no VehicleNumber,TCS.Origin TCSOrigin,
            TCS.Destination TCSDestination, CAST(TCS.Total AS DECIMAL(10, 2))  LorryHire 
            FROM tcs_entry TCS WHERE tcs.TCS_NO='" + request.request.TCSNumber + "' AND TCS.LORRY_HIRE IS NULL and " +
                "'" + request.request.LoginBranch + "' IN (tcs.Destination,TCS.ORIGIN) and status='Open' and (tcs_status='close' or tcs_status is null)";


                return await _context.Database
                   .SqlQueryRaw<ShowTCSDetailResponse>(query)
                   .ToListAsync(ct);
            }
            catch(Exception ex)
            {
                throw;
            }
        }

    }
}
