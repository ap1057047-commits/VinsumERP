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
    public class GetContractDetailHandler :
    IRequestHandler<GetContractDetailQuery,
                    List<Dictionary<string, object>>>
    {
        private readonly ERPContext _db;

        public GetContractDetailHandler(ERPContext db) => _db = db;

        public async Task<List<Dictionary<string, object>>> Handle(
            GetContractDetailQuery request, CancellationToken ct)
        {
            string sql = @$"
        SELECT BM.NEW_ZONE,C.BRANCH,CR.CUSTOMER_CODE,C.CUSTOMER_NAME,
               FROM_BRANCH,TO_BRANCH,MODE,CHARGE_TYPE,
               ISNULL(TAT_HRS,0) [TAT (HOURS)],
               VEHICLE_TYPE,
               ISNULL(MINIMUM_WEIGHT,0) MINIMUM_WEIGHT,
               FORMAT(CM.VALID_FROM_DATE,'dd-MMM-yyyy') VALID_FROM_DATE,
               FORMAT(CM.VALID_TO_DATE,'dd-MMM-yyyy') VALID_TO_DATE,
               CM.DIESEL_RATE,
               ISNULL(RATE,0) RATE,
               ISNULL(FREIGHT,0) FREIGHT,
               ISNULL(FUEL,0) FUEL,
               ISNULL(DKT,0) DKT,
               ISNULL(WB,0) WB,
               ISNULL(PICKUP,0) PICKUP,
               ISNULL(DELIVERY,0) DELIVERY,
               ISNULL(ODA_PICKUP,0) ODA_PICKUP,
               ISNULL(ODA_DELIVERY,0) ODA_DELIVERY,
               ISNULL(ROV_FOV_PER,0) ROV_FOV_PER,
               ISNULL(TO_PAY,0) TO_PAY,
               ISNULL(COD,0) COD,
               ISNULL(DACC,0) DACC,
               ISNULL(MINIMUN,0) MINIMUN,
               ISNULL(CR.CFT,0) CFT,
               ISNULL(LOADING,0) LOADING,
               ISNULL(UNLOADING,0) UNLOADING,
               ISNULL(MATHADI,0) MATHADI,
               ISNULL(HAMALI,0) HAMALI,
               ISNULL(EMPTY_REVERSAL,0) EMPTY_REVERSAL,
               ISNULL(EMPTY_LOCAL_REVERSAL,0) EMPTY_LOCAL_REVERSAL,
               ISNULL(WH,0) WH,
               ISNULL(MISC,0) MISC
        FROM CUSTOMER_RATE_MASTER_NEW CR
        JOIN CUSTOMER_CONTRACT_MASTER_NEW CM
             ON CR.CONTRACT_NO=CM.Contract_No
        JOIN CUSTOMER C
             ON CR.CUSTOMER_CODE=C.CUSTOMER_CODE
        JOIN BRANCH_MASTER BM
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
                  ELSE '{request.CustomerCode}' END)";

            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            return await ToDictionaryListHelper.ToDictionaryList(cmd, ct);
        }
    }
}
