using MediatR;
using Microsoft.Extensions.Configuration;
using ERP.Infrastructure.Data;
using ERP.Application.Queries.BrnConnectivityData;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers.BrnConnectivityData
{
    public class GetBrnConnectivityReportQueryHandler
        : IRequestHandler<GetBrnConnectivityReportQuery, DataTable>
    {
        private readonly IConfiguration _configuration;

        public GetBrnConnectivityReportQueryHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<DataTable> Handle(
            GetBrnConnectivityReportQuery request,
            CancellationToken cancellationToken)
        {
            string frmbrn = "";
            string tobrn = "";
            string Qry = "";

            if (request.OBranches != null)
            {
                foreach (var b in request.OBranches)
                    frmbrn += "'" + b + "',";
                if (frmbrn != "")
                    frmbrn = frmbrn.Substring(0, frmbrn.Length - 1);
            }

            if (request.DBranches != null)
            {
                foreach (var b in request.DBranches)
                    tobrn += "'" + b + "',";
                if (tobrn != "")
                    tobrn = tobrn.Substring(0, tobrn.Length - 1);
            }

            if (!string.IsNullOrEmpty(request.OZone))
                Qry += @" AND BM.NEW_ZONE='" + request.OZone + @"'";

            if (!string.IsNullOrEmpty(request.OZone) && !string.IsNullOrEmpty(request.DZone))
                Qry += @" AND BM.NEW_ZONE='" + request.OZone + @"' AND BM1.NEW_ZONE='" + request.DZone + @"'";

            if (!string.IsNullOrEmpty(request.OZone) && !string.IsNullOrEmpty(frmbrn) && !string.IsNullOrEmpty(request.DZone))
                Qry += @" AND BM.NEW_ZONE='" + request.OZone + @"' AND BM.BRANCH_CODE IN (" + frmbrn + @") AND BM1.NEW_ZONE='" + request.DZone + @"'";

            if (!string.IsNullOrEmpty(request.OZone) && !string.IsNullOrEmpty(frmbrn))
                Qry += @" AND BM.NEW_ZONE='" + request.OZone + @"' AND BM.BRANCH_CODE IN (" + frmbrn + @")";

            if (!string.IsNullOrEmpty(request.DZone) && !string.IsNullOrEmpty(tobrn))
                Qry += @" And BM1.NEW_ZONE='" + request.DZone + @"' AND BM1.BRANCH_CODE IN (" + tobrn + @")";

            if (!string.IsNullOrEmpty(request.OZone) && !string.IsNullOrEmpty(frmbrn)
                && !string.IsNullOrEmpty(request.DZone) && !string.IsNullOrEmpty(tobrn))
                Qry += @" And BM.NEW_ZONE='" + request.OZone + @"' AND BM.BRANCH_CODE IN (" + frmbrn + @")  
                          and BM1.NEW_ZONE='" + request.DZone + @"' AND BM1.BRANCH_CODE IN (" + tobrn + @") ";

            string sql = @"DECLARE @FROMDT VARCHAR(100)='" + request.FromDate + @"'
                            DECLARE @TODT VARCHAR(100)='" + request.ToDate + @"'
                            SELECT A.DWBNO AS DOCKET_NO,CONVERT( VARCHAR, A.DWB_DATE,106) DWB_DATE,
                            A.ORIGIN,A.DESTINATION,B.MNFHDRID CHALLAN_NO,
                            CASE WHEN M.MANIFESTTYPE='PC' THEN 'Pickup'
                                 WHEN M.MANIFESTTYPE='LC' THEN 'Local'
                                 WHEN M.MANIFESTTYPE='RC' THEN 'Route'
                                 WHEN M.MANIFESTTYPE='DC' THEN 'DRS'
                                 ELSE 'Supplymentry' END AS CHALLAN_TYPE,
                            M.FROMBRN FROM_BRANCH,CAST(M.ENTRY_ON AS VARCHAR) FROM_DATE,
                            M.TOBRN TO_BRANCH,CAST(M.ACK_DATE AS VARCHAR) TO_DATE,
                            RIGHT('0' + CAST(DATEDIFF(HOUR, M.ENTRY_ON, M.Ack_Date) AS VARCHAR), 2) + ':' 
                            + RIGHT('0' + CAST(DATEDIFF(MINUTE, M.ENTRY_ON, M.Ack_Date) % 60 AS VARCHAR), 2) + '--HH:MM' AS INTRASIT_TIME,
                            M.LORRYID VEHICLE_NO,
                            ISNULL((SELECT TOP 1 ADDRESS FROM FLEETX_GPS_TRACKING_DATA F,FLEETX_GPS_CLN_DATA FC  
                            WHERE F.VEHICLE_NO=M.LORRYID AND FC.MNFHDRID=M.MNFHDRID  
                            ORDER BY F.LAST_UPDATE_AT DESC ),'Location Not Found ???????') AS LOCATION,
                            CASE WHEN M.TOBRN=A.DESTINATION AND M.MANIFESTTYPE='RC'
                                 THEN CAST(M.ACK_DATE AS VARCHAR) ELSE NULL END [ACTUAL REPOTING DATE],
                            ISNULL((SELECT ISNULL(BTM.TT_DAYS,0)
                            FROM BRANCH_TRANSIT_MASTER BTM
                            WHERE BTM.FROM_BRANCH=A.ORIGIN AND BTM.TO_BRANCH=A.DESTINATION
                            AND M.MANIFESTTYPE='RC' AND M.TOBRN=A.DESTINATION),0) TAT_DAYS,
                            CASE WHEN M.TOBRN=A.DESTINATION AND M.MANIFESTTYPE='RC'
                                 THEN DATEDIFF(DAY, A.DWB_DATE, CAST(M.ACK_DATE AS DATE))
                                 ELSE 0 END AS ACTUAL_DELAY_DAYS,
                            CASE WHEN M.ACK_DATE IS NULL THEN 'Intrasit' ELSE 'Reached' END STATUS
                            FROM DWB_DATA A ,TBLMNFDETAIL B,MNFHEADER M ,BRANCH_MASTER BM,BRANCH_MASTER BM1
                            WHERE A.DWBNO=B.DWBNO AND M.MNFHDRID=B.MNFHDRID
                            AND M.LORRYID NOT IN ('SELF','DATATRANSFER')
                            AND A.ORIGIN=BM.BRANCH_CODE AND A.DESTINATION=BM1.BRANCH_CODE
                            AND A.DELIVERY_TIME IS NULL AND M.MANIFESTTYPE !='DC'
                            AND A.DWB_DATE BETWEEN @FROMDT AND @TODT "
                            + Qry + @" ORDER BY 2,1";

            classTransConnection oper =
                new classTransConnection(_configuration);

            DataSet ds = oper.getDataSet(sql);

            return ds.Tables[0];
        }
    }
}
