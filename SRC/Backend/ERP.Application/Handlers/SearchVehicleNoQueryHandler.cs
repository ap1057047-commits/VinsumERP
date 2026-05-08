using MediatR;
using ERP.Application.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class SearchVehicleNoQueryHandler : IRequestHandler<SearchVehicleNoQuery, IEnumerable<string>>
    {
        private readonly ERPContext _context;

        public SearchVehicleNoQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<string>> Handle(SearchVehicleNoQuery request, CancellationToken cancellationToken)
        {
            string rawSql = "";
            var sqlParameters = new List<SqlParameter>();
            const string likeClause = "Vehicle_no like '%' + @PrefixText + '%'";

            if (request.ContextKey == "MKT")
            {
                rawSql = $@"
                    select VEHICLE_NO from vehicle_master 
                    where isactive in ('Y','A')
                    and status='Active'
                    AND Vendor_Code IS NULL
                    AND 1=CASE WHEN VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='MKT' THEN 1 ELSE 2 END 
                    and VEHICLE_NO NOT IN (SELECT DISTINCT VEHICLE_NO FROM FLEET_EXPENSE_MASTER) 
                    and {likeClause}";

            }
            else if (request.ContextKey == "VTB" || request.ContextKey == "VM" || request.ContextKey == "VPKG" || request.ContextKey == "VPKM")
            {
                rawSql = $@"
                    DECLARE @CKEY VARCHAR(50)=@ContextKey;
                    select VEHICLE_NO from vehicle_master 
                    where isactive in ('Y','A') 
                    and status='Active' 
                    AND Vendor_Code IS NOT NULL 
                    and {likeClause}
                    AND 1=CASE 
                    WHEN @CKEY='VTB' AND (VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='VTB') THEN 1 
                    WHEN @CKEY='VM' AND (VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='VM') THEN 1 
                    WHEN @CKEY='VPKG' AND (VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='VPKG') THEN 1 
                    WHEN @CKEY='VPKM' AND (VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='VPKM') THEN 1 
                        ELSE 2 END";

                sqlParameters.Add(new SqlParameter("@ContextKey", request.ContextKey));
            }
            else if (request.ContextKey == "OWN")
            {
                rawSql = $@"
                    select DISTINCT A.VEHICLE_NO from Vehicle_Master A
                    join FLEET_EXPENSE_MASTER B WITH(NOLOCK) ON (A.VEHICLE_NO=B.VEHICLE_NO) 
                    where 1=CASE WHEN VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='OWN' THEN 1 ELSE 2 END 
                    and A.{likeClause}";
            }
            else if (request.ContextKey == "DATATRANSFER")
            {
                rawSql = $@"
                    select VEHICLE_NO from vehicle_master
                    where isactive in ('Y','A') 
                    and status='Active' 
                    AND Vendor_Code IS NULL 
                    AND 1=CASE WHEN VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='DATATRANSFER' THEN 1 ELSE 2 END 
                    and (VEHICLE_NO LIKE '%DATATRANSFER%' OR VEHICLE_NO LIKE '%SELF%') 
                    and {likeClause}";
            }
            else
            {
                return Enumerable.Empty<string>();
            }

            sqlParameters.Add(new SqlParameter("@PrefixText", request.PrefixText));

            var vehicleNos = await _context.Database
                .SqlQueryRaw<string>(rawSql, sqlParameters.ToArray())
                .ToListAsync(cancellationToken);

            return vehicleNos;
        }
    }
}