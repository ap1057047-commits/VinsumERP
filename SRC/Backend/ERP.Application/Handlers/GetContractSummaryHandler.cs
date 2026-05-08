using ERP.Application.Helpers;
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
    public class GetContractSummaryHandler : IRequestHandler<GetContractSummaryQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _db;

        public GetContractSummaryHandler(ERPContext db) => _db = db;

        public async Task<List<Dictionary<string, object>>> Handle(
            GetContractSummaryQuery request,
            CancellationToken ct)
        {
            string sql = $@"
        SELECT C.BRANCH,C.CUSTOMER_CODE,C.CUSTOMER_NAME,
               A.CONTRACT_NO,
               CONVERT(VARCHAR,A.VALID_FROM_DATE,106) VALID_FROM_DATE,
               CONVERT(VARCHAR,A.VALID_TO_DATE,106) VALID_TO_DATE,
               A.APPLICABLE,A.DIESEL_RATE,A.CREDITDAYS CREDIT_DAYS,
               A.DEMURRAGEFREEDAYS DEMURRAGE_FREE_DAYS,
               A.LOADINGUNLOADINGSCOPE LOADING_UNLOADING_SCOPE ,
               A.SALESPERSONCODENAME SALES_PERSON_NAME,
               A.WAREHOUSESERVICE WAREHOUSE_SERVICE,
               A.DIESELHIKECLAUSE DIESEL_HIKE_CLAUSE,
               A.PICKUPCHARGE PICKUP_CHARGE,
               A.DELIVERYCHARGE DELIVERY_CHARGES,
               A.FOV,A.FUELCHARGE FUEL_CHARGE,
               A.UNIONCHARGE UNION_CHARGE,
               A.CFT_KG CFT,
               A.DOCKETCHARGE DOCKET_CHARGE,
               A.GREENTAX GREEN_TAX,
               A.MINIMUMWEIGHT MINIMUM_WEIGHT,
               A.AIRWAYBILL AIRWAY_WILL,
               A.REMARKS
        FROM CUSTOMER_CONTRACT_MASTER_NEW A WITH(NOLOCK)
        JOIN CUSTOMER C WITH(NOLOCK)
             ON A.CUSTOMER_CODE=C.CUSTOMER_CODE
        JOIN BRANCH_MASTER BM WITH(NOLOCK)
             ON BM.BRANCH_CODE=C.BRANCH
        WHERE BM.NEW_ZONE=
            (CASE WHEN '{request.Zone}'=''
                  THEN BM.NEW_ZONE
                  ELSE '{request.Zone}' END)
          AND BM.BRANCH_CODE=
            (CASE WHEN '{request.Branch}'=''
                  THEN BM.BRANCH_CODE
                  ELSE '{request.Branch}' END)
          AND C.CUSTOMER_CODE=
            (CASE WHEN '{request.CustomerCode}'=''
                  THEN C.CUSTOMER_CODE
                  ELSE '{request.CustomerCode}' END)
        ";

            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            return await ToDictionaryListHelper.ToDictionaryList(cmd, ct);
        }
    }
}
