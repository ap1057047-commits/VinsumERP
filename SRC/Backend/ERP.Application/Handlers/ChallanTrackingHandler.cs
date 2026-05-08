using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text;

namespace ERP.Application.Handlers
{
    public class ChallanTrackingHandler :
        IRequestHandler<GetChallanTrackingReportQuery, List<Dictionary<string, object>>>,
        IRequestHandler<ExportChallanTrackingCommand, ChallanTrackingExportResponse>
    {
        private readonly ERPContext _context;

        public ChallanTrackingHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetChallanTrackingReportQuery request, CancellationToken cancellationToken)
        {
            var query = GetQuery();
            var dt = await GetDataTableAsync(query, cancellationToken,
                new SqlParameter("@fromDate", request.FromDate),
                new SqlParameter("@toDate", request.ToDate));

            var result = new List<Dictionary<string, object>>();
            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                }
                result.Add(dict);
            }
            return result;
        }

        public async Task<ChallanTrackingExportResponse> Handle(ExportChallanTrackingCommand request, CancellationToken cancellationToken)
        {
            var query = GetQuery();
            var dt = await GetDataTableAsync(query, cancellationToken,
                new SqlParameter("@fromDate", request.FromDate),
                new SqlParameter("@toDate", request.ToDate));

            var csv = DataTableToCsv(dt);
            var bytes = Encoding.UTF8.GetBytes(csv);

            return new ChallanTrackingExportResponse
            {
                FileContent = bytes,
                FileName = "ChallanTrackingCostReport.csv"
            };
        }

        private async Task<DataTable> GetDataTableAsync(string sql, CancellationToken cancellationToken, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;

            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    if (parameters != null)
                    {
                        foreach (var p in parameters) cmd.Parameters.Add(p);
                    }
                    if (!wasOpen) await conn.OpenAsync(cancellationToken);
                    using (var da = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                {
                    await conn.CloseAsync();
                }
            }

            return dt;
        }

        private string DataTableToCsv(DataTable dt)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(dt.Columns[i].ColumnName);
            }
            sb.AppendLine();
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    var val = row[i]?.ToString() ?? string.Empty;
                    if (val.Contains(",") || val.Contains("\n") || val.Contains("\r") || val.Contains("\""))
                    {
                        val = "\"" + val.Replace("\"", "\"\"") + "\"";
                    }
                    sb.Append(val);
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private string GetQuery()
        {
            return @"SELECT DISTINCT BM.NEW_ZONE ORGN_ZONE,DEST.NEW_ZONE DEST_ZONE,CASE WHEN MNF.ManifestType IN ('RC') THEN 'Route' ELSE 'Local' END [ROUTE],FORMAT(MNF.ManifestDate,'dd-MMM-yyyy') [Challan_TCS_DATE]
        ,CASE WHEN VM.VENDOR_CODE IS NULL THEN 'Market' ELSE 'Vendor' END [TCS_TYPE],VNDR.VENDOR_NAME [VENDOR_BROKER_NAME], NULL [HIRE_BY],MNF.LorryId AS VEHICLE_NO
        ,VM.vehicle_size AS VEHICLE_TYPE,MNF.FromBrn AS FROM_BRN,NULL VIA,MNF.ToBrn AS TO_BRN,NULL TCS_NO,MNF.MnfHdrId AS CHALLAN_NO,0 HIRE_AMT,VM.capacity AS VEHICLE_CAPACITY,MNF.ManifestWeight AS [CHALLAN_TCS_WEIGHT]
        ,NULL TCS_REMARKS,0 WEIGHT_LOSS,0 COST_PER_KG,NULL REMARKS,ISNULL(TM.DISTANCE,MNF.Kilometer) Distance
        FROM MNFHEADER MNF
        JOIN VEHICLE_MASTER VM WITH(NOLOCK) ON (MNF.LORRYID=VM.VEHICLE_NO)
        LEFT JOIN VENDOR_MASTER VNDR WITH(NOLOCK) ON (VM.VENDOR_CODE=VNDR.VENDOR_CODE)
        JOIN Branch_Master BM WITH(NOLOCK) ON (MNF.FROMBRN=BM.Branch_Code)
        JOIN Branch_Master DEST WITH(NOLOCK) ON (MNF.ToBrn=DEST.Branch_Code)
        LEFT JOIN BRANCH_TRANSIT_MASTER TM ON ((MNF.FromBrn=TM.FROM_BRANCH AND MNF.ToBrn=TM.TO_BRANCH) OR (MNF.FromBrn=TM.TO_BRANCH AND MNF.ToBrn=TM.FROM_BRANCH))
        WHERE MNF.LorryId NOT IN ('AUTO','BIKE','AUTO12345','BIKEPB656384','BYHAND12345','BYRIKSHA1234','CCFCHD2222','DATA6801','DATATRANSFER','GB1000','GODOWNDLY','HR11HR1111','SELF','TAXI1B2636','VOLVO')  
        AND MNF.ManifestDate between @fromDate AND @toDate AND MNF.REFNO IS NULL AND MNF.LorryId IS NOT NULL
        UNION
        SELECT BM.NEW_ZONE ORGN_ZONE,DEST.NEW_ZONE DEST_ZONE,CASE WHEN TCS.TCS_TYPE IN ('TC') THEN 'Route' ELSE 'Local' END [ROUTE],FORMAT(TCS.DATE,'dd-MMM-yyyy') Challan_TCS_DATE
        ,CASE WHEN TCS.VEHICLE_TYPE  IN ('MO') THEN 'Market' ELSE 'Vendor' END [TCS_TYPE],CASE WHEN TCS.VEHICLE_TYPE='VO' THEN VNDR.VENDOR_NAME ELSE BRKR.broker_name END [VENDOR_BROKER_NAME], NULL [HIRE_BY],TCS.Vehicle_no AS VEHICLE_NO
        ,VM.vehicle_size AS VEHICLE_TYPE,TCS.Origin AS FROM_BRN,CONCAT(ISNULL(TCS.Via1,''),',',ISNULL(TCS.Via2,''),',',ISNULL(TCS.Via3,''),',',ISNULL(TCS.Via4,''),',',ISNULL(TCS.Via5,'')) VIA,TCS.DESTINATION AS TO_BRN,TCS.TCS_NO TCS_NO,NULL AS CHALLAN_NO
        ,ISNULL(TCS.lorry_hire,TCS.Total) HIRE_AMT,VM.capacity AS VEHICLE_CAPACITY,TCS.TCSWeight AS CHALLAN_TCS_WEIGHT
        ,TCS.remark TCS_REMARKS,CASE WHEN ISNULL(VM.capacity,0)<ISNULL(TCS.TCSWeight,0) THEN 0 ELSE ISNULL(VM.capacity,0)-ISNULL(TCS.TCSWeight,0) END WEIGHT_LOSS,CAST(CAST(ISNULL(TCS.lorry_hire,TCS.Total) AS DECIMAL(18,2))/CAST(TCS.TCSWeight AS DECIMAL(18,2)) AS DECIMAL(18,2)) COST_PER_KG,CASE WHEN CLN.TOT_CLN<=1 THEN 'FTL' WHEN CLN.TOT_CLN>1 THEN 'Hub-To-Hub' END  REMARKS,ISNULL(TM.DISTANCE,0) Distance
        FROM TCS_ENTRY TCS
        JOIN Branch_Master BM WITH(NOLOCK) ON (TCS.Origin=BM.Branch_Code)
        JOIN Branch_Master DEST WITH(NOLOCK) ON (TCS.Destination=DEST.Branch_Code)
        JOIN VEHICLE_MASTER VM WITH(NOLOCK) ON (TCS.Vehicle_no=VM.VEHICLE_NO)
        LEFT JOIN VENDOR_MASTER VNDR WITH(NOLOCK) ON (VNDR.VENDOR_CODE=TCS.vendercode)
        LEFT JOIN (SELECT A.REQUEST_NO,B.broker_code,B.broker_name FROM MARKET_VEHICLE_REQUEST A WITH(NOLOCK) JOIN BROKER_MASTER B WITH(NOLOCK) ON (A.BROKER_CODE=B.BROKER_CODE)
        WHERE A.request_status='Approved' AND REQUEST_TCS='CLOSE') BRKR ON (TCS.requirement_no=BRKR.request_no)
        JOIN (SELECT REFNO,COUNT(DISTINCT A.MNFHDRID) TOT_CLN FROM MNFHEADER A WITH(NOLOCK) GROUP BY REFNO) CLN ON (CLN.RefNo=TCS.TCS_NO)
        LEFT JOIN BRANCH_TRANSIT_MASTER TM ON ((TCS.Origin=TM.FROM_BRANCH AND TCS.Destination=TM.TO_BRANCH) OR (TCS.Origin=TM.TO_BRANCH AND TCS.Destination=TM.FROM_BRANCH))
        WHERE TCS.TCSWeight<>0 AND CAST(TCS.DATE AS DATE) BETWEEN @fromDate AND @toDate
        AND EXISTS (SELECT 'X' FROM MNFHEADER A WHERE TCS.TCS_NO=A.RefNo AND TCS.Vehicle_no=A.LorryId)";
        }
    }
}
