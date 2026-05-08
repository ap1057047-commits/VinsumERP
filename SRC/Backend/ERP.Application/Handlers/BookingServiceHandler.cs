using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class BookingServiceHandler : IRequestHandler<GetBookingServiceReportQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _context;

        public BookingServiceHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetBookingServiceReportQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                string ValidateAndJoin(string[] arr)
                {
                    // Return null for invalid or empty arrays so caller can decide fallback
                    if (arr == null || arr.Length == 0) return null;
                    foreach (var a in arr)
                    {
                        if (string.IsNullOrWhiteSpace(a)) return null;
                        foreach (var ch in a)
                        {
                            if (!(char.IsLetterOrDigit(ch) || ch == '_' || ch == '-')) return null;
                        }
                    }
                    // escape single quotes just in case and wrap each item in quotes
                    return string.Join(",", Array.ConvertAll(arr, s => "'" + s.Replace("'", "''") + "'"));
                }

                var originList = ValidateAndJoin(request.Origins);
                // if caller passed no origins, we fallback to an empty matching set to avoid SQL syntax errors
                if (originList == null) originList = "''";
                var destList = ValidateAndJoin(request.Destinations);
                if (destList == null) destList = "''";

                string sql = string.Empty;

                switch (request.ReportType)
                {
                    case "BS":
                        sql = @"WITH A AS(
                    SELECT DWB.DWBNO ,BM.NEW_ZONE [ZONE],DWB.ORIGIN,DWB.DESTINATION,CNOR.CUSTOMER_CODE CNOR_CODE,CNOR.CUSTOMER_NAME [CNOR],CNEE.CUSTOMER_CODE CNEE_CODE,CNEE.CUSTOMER_NAME [CNEE],DWB.ACTUALWEIGHT [ACTWT],CAST(DWB.DWB_DATE AS DATE) BKGDT,
                    DWB.DELIVERY_BRN as  'DELIVERY_BRN',convert(varchar(11),DWB.DELIVERY_TIME,(106)) [Dly Date],
                    case when DWB.PRODUCT_CODE='TRAIN' THEN 'TRAIN' when DWB.PRODUCT_CODE='AIR' THEN 'AIR' ELSE 'ROAD' END ServiceMode,DWB.CREATE_DATE
                    FROM DWB_DATA DWB
                    JOIN BRANCH_MASTER BM ON (DWB.ORIGIN=BM.BRANCH_CODE)
                    JOIN CUSTOMER CNOR ON (DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE)
                    JOIN CUSTOMER CNEE ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
                    WHERE DWB.PAYMENT_TYPE IN ('BOD','FOD','TBB','PAID') 
                    ),CLN AS
                    (SELECT B.DWBNO,CONVERT(VARCHAR,A.MANIFESTDATE,106) MANIFEST_DATE,CAST(A.TOBRN AS VARCHAR) TOBRN,CONVERT(VARCHAR,A.ACK_DATE,106)  ACK_DATE,A.Entry_On,ROW_NUMBER() OVER (PARTITION BY B.DWBNO ORDER BY A.MNFHDRID) R
                    FROM MNFHEADER A JOIN TBLMNFDETAIL B ON (A.MNFHDRID=B.MNFHDRID) WHERE A.ManifestType NOT IN ('PC','DC'))
                    SELECT A.[ZONE],A.ORIGIN [Origin],COUNT(DISTINCT A.DWBNO) [Total Docket],SUM(CASE WHEN DATEDIFF(HH,A.CREATE_DATE,CLN.Entry_On)<=12 THEN 1 ELSE 0 END) [CLN Within 12 Hrs]
                    ,SUM(CASE WHEN DATEDIFF(HH,A.CREATE_DATE,CLN.Entry_On)>12 AND DATEDIFF(HH,A.CREATE_DATE,CLN.Entry_On)<=24 THEN 1 ELSE 0 END) [CLN Within 12-24 Hrs]
                    ,SUM(CASE WHEN DATEDIFF(HH,A.CREATE_DATE,CLN.Entry_On)>24 THEN 1 ELSE 0 END) [CLN Greater 24 Hrs]
                    ,SUM(CASE WHEN CLN.Dwbno IS NULL THEN 1 ELSE 0 END) [CLN Not Created]
                    FROM A
                    LEFT JOIN CLN ON (A.DWBNO=CLN.DWBNO AND CLN.R=1)
                    WHERE A.BKGDT BETWEEN @fromDate AND @toDate AND A.ORIGIN IN (" + originList + ") AND A.DESTINATION IN (" + destList + @")
                    AND 1 = CASE WHEN CLN.Dwbno IS NOT NULL THEN 1 WHEN CLN.Dwbno IS NULL AND A.DELIVERY_BRN IS NULL THEN 1 ELSE 0 END
                    GROUP BY A.ORIGIN,A.ZONE ORDER BY 1";
                        break;
                    case "BD":
                        sql = @"WITH A AS(
                    SELECT DWB.DWBNO,BM.NEW_ZONE [ZONE] ,DWB.ORIGIN,DWB.DESTINATION,CNOR.CUSTOMER_CODE CNOR_CODE,CNOR.CUSTOMER_NAME [CNOR],CNEE.CUSTOMER_CODE CNEE_CODE,CNEE.CUSTOMER_NAME [CNEE]
                    ,DWB.ACTUALWEIGHT [ACTWT],CAST(DWB.DWB_DATE AS DATE) BKGDT,DWB.DELIVERY_BRN as  'DELIVERY_BRN',convert(varchar(11),DWB.DELIVERY_TIME,(106)) [Dly Date],
                    DWB.PRODUCT_CODE ServiceMode,DWB.CREATE_DATE
                    FROM DWB_DATA DWB
                    JOIN BRANCH_MASTER BM ON (DWB.ORIGIN=BM.BRANCH_CODE)
                    JOIN CUSTOMER CNOR ON (DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE)
                    JOIN CUSTOMER CNEE ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
                    WHERE DWB.PAYMENT_TYPE IN ('BOD','FOD','TBB','PAID') 
                    AND CAST(DWB.DWB_DATE AS DATE) BETWEEN @fromDate AND @toDate
                    ),CLN AS
                    (
                    SELECT B.DWBNO,A.MNFHDRID,CAST(A.TOBRN AS VARCHAR) TOBRN,A.Entry_On
                    FROM MNFHEADER A 
                    JOIN TBLMNFDETAIL B ON (A.MNFHDRID=B.MNFHDRID) 
                    JOIN (SELECT D.MNFHDRID,E.DWBNO,D.MANIFESTTYPE FROM MNFHEADER D JOIN TBLMNFDETAIL E ON (D.MNFHDRID=E.MNFHDRID) WHERE D.ManifestType NOT IN ('PC','DC')) C ON (B.Dwbno=C.Dwbno)
                    WHERE A.ManifestType NOT IN ('PC','DC')
                    GROUP BY B.DWBNO,A.MNFHDRID,CAST(A.TOBRN AS VARCHAR),A.Entry_On,B.MnfHdrId
                    ,A.Entry_On HAVING B.MnfHdrId=MIN(C.MnfHdrId)
                    )
                    SELECT A.[ZONE],A.ORIGIN [Origin],A.DESTINATION [Destination],A.DWBNO [Docket],FORMAT(A.CREATE_DATE,'dd-MMM-yyyy HH:mm:ss') [Docket Date]
                    ,A.SERVICEMODE,CLN.MnfHdrId [CLN No.],FORMAT(CLN.Entry_On,'dd-MMM-yyyy HH:mm:ss') [CLN Entry On],CLN.TOBRN [Dispatch To],DATEDIFF(HH,A.CREATE_DATE,CLN.Entry_On) Hrs
                    FROM A LEFT JOIN CLN ON (A.DWBNO=CLN.Dwbno)
                    WHERE A.BKGDT BETWEEN @fromDate AND @toDate AND A.ORIGIN IN (" + originList + ") AND A.DESTINATION IN (" + destList + @") 
                    ORDER BY A.ORIGIN,A.ZONE,A.DESTINATION,A.CREATE_DATE";
                        break;
                    case "HD":
                        sql = @"WITH A AS(
                    SELECT DWB.DWBNO,BM.NEW_ZONE [ZONE] ,DWB.ORIGIN,DWB.DESTINATION,CNOR.CUSTOMER_CODE CNOR_CODE,CNOR.CUSTOMER_NAME [CNOR],CNEE.CUSTOMER_CODE CNEE_CODE,CNEE.CUSTOMER_NAME [CNEE],DWB.ACTUALWEIGHT [ACTWT],CAST(DWB.DWB_DATE AS DATE) BKGDT,
                    DWB.DELIVERY_BRN as  'DELIVERY_BRN',convert(varchar(11),DWB.DELIVERY_TIME,(106)) [Dly Date],
                    case when DWB.PRODUCT_CODE='TRAIN' THEN 'TRAIN' when DWB.PRODUCT_CODE='AIR' THEN 'AIR' ELSE 'ROAD' END ServiceMode,DWB.CREATE_DATE
                    FROM DWB_DATA DWB
                    JOIN BRANCH_MASTER BM ON (DWB.ORIGIN=BM.BRANCH_CODE)
                    JOIN CUSTOMER CNOR ON (DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE)
                    JOIN CUSTOMER CNEE ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
                    WHERE DWB.PAYMENT_TYPE IN ('BOD','FOD','TBB','PAID') 
                    )
                    ,CLN AS
                    (SELECT B.DWBNO,A.MNFHDRID,CONVERT(VARCHAR,A.MANIFESTDATE,106) MANIFEST_DATE,CAST(A.TOBRN AS VARCHAR) TOBRN,A.FromBrn,CONVERT(VARCHAR,A.ACK_DATE,106)  ACK_DATE,A.Entry_On,ROW_NUMBER() OVER (PARTITION BY B.DWBNO ORDER BY A.MNFHDRID) R
                    FROM MNFHEADER A JOIN TBLMNFDETAIL B ON (A.MNFHDRID=B.MNFHDRID) WHERE A.ManifestType NOT IN ('PC','DC') AND A.FromBrn<>A.ToBrn)
                    SELECT 
                    HS.Location,FORMAT(HS.IN_DATE,'dd-MMM-yyyy HH:mm:ss') [Receive Date],A.DWBNO [Docket],FORMAT(A.CREATE_DATE,'dd-MMM-yyyy HH:mm:ss') [Docket Date],A.[ZONE],A.ORIGIN [Origin],A.DESTINATION [Destination]
                    ,CLN.MnfHdrId [CLN No.],FORMAT(CLN.Entry_On,'dd-MMM-yyyy HH:mm:ss') [CLN Entry On],CLN.TOBRN [Dispatch To],DATEDIFF(HH,HS.IN_DATE,CLN.Entry_On) Hrs
                    FROM A
                    JOIN HUBSTOCK HS ON (A.DWBNO=HS.DWBNO AND HS.LOCATION IN (" + originList + @")   AND CAST(HS.IN_DATE AS DATE) BETWEEN @fromDate AND @toDate AND A.ORIGIN<>HS.Location AND A.DESTINATION<>HS.Location)
                    LEFT JOIN CLN ON(HS.DWBNO= CLN.DWBNO AND CLN.FROMBRN= HS.LOCATION AND HS.Out_Manifest= CLN.MnfHdrId)
                    WHERE HS.IN_MANIFEST = (SELECT MAX(HSA.IN_MANIFEST) FROM HUBSTOCK HSA WHERE HSA.DWBNO = HS.DWBNO AND HS.LOCATION = HSA.LOCATION)";
                        break;
                    case "HS":
                        sql = @"WITH A AS(
                    SELECT DWB.DWBNO,BM.NEW_ZONE [ZONE] ,DWB.ORIGIN,DWB.DESTINATION,CNOR.CUSTOMER_CODE CNOR_CODE,CNOR.CUSTOMER_NAME [CNOR],CNEE.CUSTOMER_CODE CNEE_CODE,CNEE.CUSTOMER_NAME [CNEE],DWB.ACTUALWEIGHT [ACTWT],CAST(DWB.DWB_DATE AS DATE) BKGDT,
                    DWB.DELIVERY_BRN as  'DELIVERY_BRN',convert(varchar(11),DWB.DELIVERY_TIME,(106)) [Dly Date],
                    case when DWB.PRODUCT_CODE='TRAIN' THEN 'TRAIN' when DWB.PRODUCT_CODE='AIR' THEN 'AIR' ELSE 'ROAD' END ServiceMode,DWB.CREATE_DATE
                    FROM DWB_DATA DWB
                    JOIN BRANCH_MASTER BM ON (DWB.ORIGIN=BM.BRANCH_CODE)
                    JOIN CUSTOMER CNOR ON (DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE)
                    JOIN CUSTOMER CNEE ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
                    WHERE DWB.PAYMENT_TYPE IN ('BOD','FOD','TBB','PAID') 
                    )
                    ,CLN AS
                    (SELECT B.DWBNO,A.MNFHDRID,CONVERT(VARCHAR,A.MANIFESTDATE,106) MANIFEST_DATE,CAST(A.TOBRN AS VARCHAR) TOBRN,A.FromBrn,CONVERT(VARCHAR,A.ACK_DATE,106)  ACK_DATE,A.Entry_On,ROW_NUMBER() OVER (PARTITION BY B.DWBNO ORDER BY A.MNFHDRID) R
                    FROM MNFHEADER A JOIN TBLMNFDETAIL B ON (A.MNFHDRID=B.MNFHDRID) WHERE A.ManifestType NOT IN ('PC','DC') AND A.FromBrn<>A.ToBrn)
                    SELECT A.[ZONE],
                    HS.Location,CONVERT(VARCHAR,HS.IN_DATE,106) [Receive Date]
                    ,COUNT(DISTINCT A.DWBNO) TOTAL_DOCKET,SUM(CASE WHEN DATEDIFF(HH,HS.IN_DATE,CLN.Entry_On)<=18 THEN 1 ELSE 0 END) [CLN Within 18 Hrs]
                    ,SUM(CASE WHEN DATEDIFF(HH,HS.IN_DATE,CLN.Entry_On)>18 AND DATEDIFF(HH,HS.IN_DATE,CLN.Entry_On)<=24 THEN 1 ELSE 0 END) [CLN Within 18-24 Hrs]
                    ,SUM(CASE WHEN DATEDIFF(HH,HS.IN_DATE,CLN.Entry_On)>24 THEN 1 ELSE 0 END) [CLN Greater 24 Hrs]
                    ,SUM(CASE WHEN CLN.Dwbno IS NULL THEN 1 ELSE 0 END) [CLN Not Created]
                    FROM A
                    JOIN HUBSTOCK HS ON (A.DWBNO=HS.DWBNO AND HS.LOCATION IN (" + originList + @")  AND CAST(HS.IN_DATE AS DATE) BETWEEN @fromDate AND @toDate AND A.ORIGIN<>HS.Location AND A.DESTINATION<>HS.Location)
                    LEFT JOIN CLN ON(HS.DWBNO= CLN.DWBNO AND CLN.FROMBRN= HS.LOCATION AND HS.Out_Manifest= CLN.MnfHdrId)
                    WHERE HS.IN_MANIFEST = (SELECT MAX(HSA.IN_MANIFEST) FROM HUBSTOCK HSA WHERE HSA.DWBNO = HS.DWBNO AND HS.LOCATION = HSA.LOCATION)
                    GROUP BY HS.Location,A.ZONE,CONVERT(VARCHAR, HS.IN_DATE, 106) ORDER BY HS.Location,CONVERT(VARCHAR, HS.IN_DATE, 106)";
                        break;
                    default:
                        throw new InvalidOperationException("Unsupported report type");
                }

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@fromDate", request.FromDate));
                    cmd.Parameters.Add(new SqlParameter("@toDate", request.ToDate));

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var list = new List<Dictionary<string, object>>();
                    foreach (DataRow r in dt.Rows)
                    {
                        var obj = new Dictionary<string, object>();
                        foreach (DataColumn c in dt.Columns)
                        {
                            obj[c.ColumnName] = r[c.ColumnName];
                        }
                        list.Add(obj);
                    }

                    return list;
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }
}
