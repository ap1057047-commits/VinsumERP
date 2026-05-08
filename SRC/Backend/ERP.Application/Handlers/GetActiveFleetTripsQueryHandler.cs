using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetActiveFleetTripsQueryHandler : IRequestHandler<GetActiveFleetTripsQuery, IEnumerable<ActiveFleetTripDto>>
    {
        private readonly ERPContext _context;

        private const string RawSql = @"WITH B AS 
            (
            SELECT A.VEHICLE_NO,A.VEHICLE_MAKE,A.DRIVER_NAME,A.LATITUDE,A.LONGITUDE,A.LAST_UPDATE_AT,A.LAST_STATUS_TIME,A.LAST_ACC_ON,
            CASE WHEN ISNULL(A.ADDRESS,'')='' THEN CAST(A.LATITUDE AS VARCHAR)+' | '+CAST(A.LONGITUDE AS VARCHAR) ELSE A.ADDRESS END [ADDRESS],A.DT
            FROM FLEETX_GPS_TRACKING_DATA A WITH(NOLOCK) 
            WHERE A.SRNO=(SELECT MAX(B.SRNO) FROM FLEETX_GPS_TRACKING_DATA B WITH(NOLOCK) WHERE A.VEHICLE_NO=B.VEHICLE_NO)
            /*AND DATEDIFF(HOUR,LAST_UPDATE_AT,GETDATE())<=10)*/
            )
            SELECT 
                A.FLEET_NO AS [FleetNo],
                FORMAT(A.FLEET_DATE,'dd-MM-yyyy') AS [TripStartDate],
                A.VEHICLE_NO AS [VehicleNo],
                B.Address AS LiveLocation,
                FORMAT(B.LAST_UPDATE_AT,'dd-MM-yyyy HH:mm') AS [LastUpdateAt],
                A.ORIGIN AS [Origin],
                A.VIA1 + CASE WHEN ISNULL(A.VIA2,'')='' THEN '' ELSE ', '+A.VIA2 END + 
                CASE WHEN ISNULL(A.Via3,'')='' THEN '' ELSE ', '+A.Via3 END + 
                CASE WHEN ISNULL(A.Via4,'')='' THEN '' ELSE ', '+A.Via4 END +
                CASE WHEN ISNULL(A.Via5,'')='' THEN '' ELSE ', '+A.Via5 END + 
                CASE WHEN ISNULL(A.Via6,'')='' THEN '' ELSE ', '+A.Via6 END + 
                CASE WHEN ISNULL(A.Via7,'')='' THEN '' ELSE ', '+A.Via7 END +
                CASE WHEN ISNULL(A.Via8,'')='' THEN '' ELSE ', '+A.Via8 END + 
                CASE WHEN ISNULL(A.Via9,'')='' THEN '' ELSE ', '+A.Via9 END + 
                CASE WHEN ISNULL(A.VIA10,'')='' THEN '' ELSE ', '+A.VIA10 END AS [ViaPoints], -- Maps to ViaPoints
                A.DESTINATION AS [Destination],
                A.DRIVER_NAME AS [DriverName],
                A.DRIVER_NO AS [DriverNo]
            FROM FLEET_ENTRY A
            LEFT JOIN B ON (A.VEHICLE_NO=B.VEHICLE_NO)
            WHERE A.CLOSEDATE IS NULL
            ORDER BY A.FLEET_DATE";

        public GetActiveFleetTripsQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ActiveFleetTripDto>> Handle(GetActiveFleetTripsQuery request, CancellationToken cancellationToken)
        {
            var results = await _context.Database
                .SqlQueryRaw<ActiveFleetTripDto>(RawSql)
                .ToListAsync(cancellationToken);
            return results;
        }
    }
}