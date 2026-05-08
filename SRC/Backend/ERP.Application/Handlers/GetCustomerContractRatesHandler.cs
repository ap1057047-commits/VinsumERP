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
    public class GetCustomerContractRatesHandler
    : IRequestHandler<GetCustomerContractRatesQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _db;

        public GetCustomerContractRatesHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<List<Dictionary<string, object>>> Handle(
            GetCustomerContractRatesQuery request,
            CancellationToken ct)
        {
            string sql = $@"
        SELECT '1' SRNO,
               FROM_BRANCH,TO_BRANCH,MODE,CHARGE_TYPE,
               ISNULL(TAT_HRS,0) TAT_HRS,VEHICLE_TYPE,
               ISNULL(MINIMUM_WEIGHT,0) MINIMUM_WEIGHT,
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
               ISNULL(CFT,0) CFT,
               ISNULL(LOADING,0) LOADING,
               ISNULL(UNLOADING,0) UNLOADING,
               ISNULL(MATHADI,0) MATHADI,
               ISNULL(HAMALI,0) HAMALI,
               ISNULL(EMPTY_REVERSAL,0) EMPTY_REVERSAL,
               ISNULL(EMPTY_LOCAL_REVERSAL,0) EMPTY_LOCAL_REVERSAL,
               ISNULL(WH,0) WH,
               ISNULL(MISC,0) MISC
        FROM CUSTOMER_RATE_MASTER_NEW
        WHERE CUSTOMER_CODE='{request.CustomerCode}'
        ORDER BY FROM_BRANCH,TO_BRANCH";

            var result = new List<Dictionary<string, object>>();

            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            using var rdr = await cmd.ExecuteReaderAsync(ct);

            while (await rdr.ReadAsync(ct))
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < rdr.FieldCount; i++)
                    row[rdr.GetName(i)] = rdr.IsDBNull(i) ? null : rdr.GetValue(i);
                result.Add(row);
            }

            return result;
        }
    }
}
