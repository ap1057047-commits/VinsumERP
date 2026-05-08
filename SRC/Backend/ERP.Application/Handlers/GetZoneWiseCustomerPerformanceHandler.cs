using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class GetZoneWiseCustomerPerformanceHandler : IRequestHandler<GetZoneWiseCustomerPerformanceQuery, List<Dictionary<string, object>>>
{
    private readonly ERPContext _dbContext;

    public GetZoneWiseCustomerPerformanceHandler(ERPContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Dictionary<string, object>>> Handle(
        GetZoneWiseCustomerPerformanceQuery request,
        CancellationToken cancellationToken)
    {
        var result = new List<Dictionary<string, object>>();

        string sql = @$"
            SELECT 
                B.NEW_ZONE AS ZONE,
                D.ORIGIN AS Branch,
                D.SHIPPER_CODE AS CUSTOMER_CODE,
                C.CUSTOMER_NAME,
                COUNT(D.DWBNO) AS TOT_DKTS,
                SUM(D.ACTUALWEIGHT) AS TOT_WEIGHT,
                SUM(D.TOTAL_CHARGE) AS TOT_AMT
            FROM DWB_DATA D 
            JOIN Branch_Master B ON D.ORIGIN = B.Branch_Code
            JOIN Customer C ON D.SHIPPER_CODE = C.CUSTOMER_CODE
            WHERE 
                D.ORIGIN != D.DESTINATION 
                AND B.ISACTIVE = 'Y' 
                AND B.NEW_ZONE != 'GGCO'
                AND D.PAYMENT_TYPE IN ('TBB', 'BOD', 'PAID', 'FOD')
                AND D.DWB_DATE BETWEEN '{request.FromDate}' AND '{request.ToDate}'
            GROUP BY 
                B.NEW_ZONE, D.ORIGIN, D.SHIPPER_CODE, C.CUSTOMER_NAME
            ORDER BY 
                B.NEW_ZONE, D.ORIGIN, D.SHIPPER_CODE
        ";

        var conn = _dbContext.Database.GetDbConnection();
        await conn.OpenAsync(cancellationToken);

        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.CommandType = System.Data.CommandType.Text;

        using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            var row = new Dictionary<string, object>();

            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] =
                    reader.IsDBNull(i) ? null : reader.GetValue(i);
            }

            result.Add(row);
        }

        return result;
    }
}
