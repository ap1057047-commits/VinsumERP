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
    public class GetCustomerMISDataHandler
    : IRequestHandler<GetCustomerMISDataQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _dbContext;

        public GetCustomerMISDataHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Dictionary<string, object>>> Handle(
            GetCustomerMISDataQuery request,
            CancellationToken cancellationToken)
        {
            var result = new List<Dictionary<string, object>>();

            string whereClause = "";
            string selectClause = "";
            string leftJoinKeyword = request.CustType.Contains("CORP") ? "" : "LEFT";

            if (!string.IsNullOrWhiteSpace(request.CustBranch))
            {
                if (request.CustType.Contains("CORP") || request.CustType == "")
                {
                    whereClause += $" AND (CNOR.BRANCH='{request.CustBranch}' " +
                                   $"OR CNEE.BRANCH='{request.CustBranch}' " +
                                   $"OR BILLCUST.BRANCH='{request.CustBranch}')";
                }
                else
                {
                    whereClause += $" AND {request.CustType}.BRANCH='{request.CustBranch}' ";
                }
            }

            if (!string.IsNullOrWhiteSpace(request.Mode))
            {
                whereClause += $" AND DWB.PRODUCT_CODE='{request.Mode}' ";
            }

            if (!string.IsNullOrWhiteSpace(request.CustomerCode))
            {
                whereClause += $" AND (CNOR.CUSTOMER_CODE='{request.CustomerCode}' " +
                               $"OR CNEE.CUSTOMER_CODE='{request.CustomerCode}' " +
                               $"OR BILLCUST.CUSTOMER_CODE='{request.CustomerCode}') ";
            }

            if (request.DktType == "WOD")
            {
                whereClause += " AND DWB.DELIVERY_TIME IS NULL ";
                selectClause += ",CONVERT(VARCHAR,DOC.DELIVERY_TIME,106) AS [Delivery Date]";
            }

            string sql = @$"
            WITH DOC AS (
                SELECT DWB.DWBNO ,
                       CONVERT(VARCHAR,DWB.DWB_DATE,106) AS BOOKING_DATE,
                       DWB.PAYMENT_TYPE,
                       DWB.PRODUCT_CODE,
                       DWB.ORIGIN,
                       DWB.DESTINATION,
                       CNOR.CUSTOMER_CODE AS CONSIGNOR_CODE,
                       CNOR.CUSTOMER_NAME AS CONSIGNOR_NAME,
                       CNEE.CUSTOMER_CODE AS CONSIGNEE_CODE,
                       CNEE.CUSTOMER_NAME AS CONSIGNEE_NAME,
                       BILLCUST.CUSTOMER_CODE AS BILL_CUST_CODE,
                       BILLCUST.CUSTOMER_NAME AS BILL_CUST_NAME,
                       DWB.ACTUALWEIGHT,
                       DWB.CHARGABLE_WEIGHT,
                       DWB.TOTAL_PCS,
                       DWB.DELIVERY_TIME,
                       ITEM.InvoiceNo,
                       CONVERT(VARCHAR,ITEM.DATE,106) AS INVOICE_DATE,
                       ITEM.ewaybillno,
                       CONVERT(VARCHAR,ITEM.ewaybilldate,106) AS EWAY_BILL_DATE,
                       ITEM.Value,
                       ITEM.ConsignorPartNo,
                       ITEM.ConsigneePartNo,
                       ITEM.ItemQty,
                       DWB.DELIVERY_BRN,
                       CONVERT(VARCHAR,EWB.VALIDUPTO,106) AS EWB_VALIDUPTO,
                       ITEM.ASNNUMBER,
                       ORGN.BRANCH_NAME,
                       ORGN.STATECODE
                FROM DWB_DATA DWB WITH (NOLOCK)
                JOIN CUSTOMER CNOR WITH (NOLOCK) ON (DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE)
                JOIN CUSTOMER CNEE WITH (NOLOCK) ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
                JOIN CUSTOMER BILLCUST WITH (NOLOCK) ON (DWB.BILL_CUSTOMER_CODE=BILLCUST.CUSTOMER_CODE)
                {leftJoinKeyword} JOIN CORP_CUSTOMER_MAST CORPCNOR WITH (NOLOCK) ON (CORPCNOR.CUSTOMER_CODE=CNOR.CUSTOMER_CODE)
                {leftJoinKeyword} JOIN CORP_CUSTOMER_MAST CORPCNEE WITH (NOLOCK) ON (CORPCNEE.CUSTOMER_CODE=CNEE.CUSTOMER_CODE)
                {leftJoinKeyword} JOIN CORP_CUSTOMER_MAST CORPBILLCUST WITH (NOLOCK) ON (CORPBILLCUST.CUSTOMER_CODE=BILLCUST.CUSTOMER_CODE)
                JOIN DWBItemDetails ITEM WITH(NOLOCK) ON (DWB.DWBNO=ITEM.Dwbno)
                JOIN (
                      SELECT DISTINCT A.BRANCH_CODE,A.BRANCH_NAME,B.STATECODE 
                      FROM BRANCH_MASTER A WITH(NOLOCK) 
                      JOIN STATEMASTER B WITH(NOLOCK) ON (A.BRANCH_STATE=B.STATECODE)
                ) ORGN 
                ON (DWB.ORIGIN=ORGN.BRANCH_CODE)
                LEFT JOIN EWAYBILLS EWB WITH(NOLOCK) ON (ITEM.EWAYBILLNO=EWB.EWBNO)
                WHERE CAST(DWB.DWB_dATE AS DATE) 
                      BETWEEN '{request.FromDate}' AND '{request.ToDate}'
                      {whereClause}
            ),
            CFT AS (
                SELECT DWBNO, SUM(ISNULL(CFTWT,0)) AS CFTWT
                FROM DWBCFTdetail WITH(NOLOCK)
                GROUP BY DWBNO
            ),
            LOC AS (
                SELECT CASE WHEN A.OUT_MANIFEST IS NULL THEN A.LOCATION ELSE NULL END AS LOCATION,
                       A.DWBNO,
                       A.IN_DATE,
                       CASE WHEN A.OUT_MANIFEST IS NULL THEN 'At Rest'
                            WHEN A.OUT_MANIFEST IS NOT NULL AND MNF.MANIFESTTYPE='DC' THEN 'Out For Delivery'
                            ELSE 'Intransit'
                       END AS STATUS,
                       MNF.LorryId
                FROM HUBSTOCK A WITH (NOLOCK)
                JOIN HUBSTOCK B WITH (NOLOCK) ON (A.DWBNO=B.DWBNO)
                LEFT JOIN MNFHEADER MNF WITH (NOLOCK) ON (A.OUT_MANIFEST=MNF.MNFHDRID)
                GROUP BY A.DWBNO,A.OUT_MANIFEST,A.LOCATION,A.ENTRY_ON,MNF.MANIFESTTYPE,A.IN_DATE,MNF.LorryId 
                HAVING A.ENTRY_ON=MAX(B.ENTRY_ON)
            ),
            CLN1 AS (
                SELECT B.DWBNO,
                       CONVERT(VARCHAR,A.MANIFESTDATE,106) AS MANIFEST_DATE,
                       A.LorryId,
                       CAST(A.TOBRN AS VARCHAR) AS TOBRN,
                       CONVERT(VARCHAR,A.ACK_DATE,106) AS ACK_DATE,
                       ROW_NUMBER() OVER (PARTITION BY B.DWBNO ORDER BY A.MNFHDRID DESC) AS R
                FROM MNFHEADER A WITH(NOLOCK)
                JOIN TBLMNFDETAIL B WITH(NOLOCK) ON (A.MNFHDRID=B.MNFHDRID)
                WHERE A.ManifestType NOT IN ('PC','DC')
            ),
            TRACKING AS (
                SELECT MNFDTL.DWBNO,
                       MNF.MNFHDRID AS [Cln No],
                       MNF.FROMBRN AS [From Brn],
                       MNF.TOBRN AS [To Brn],
                       CONVERT(VARCHAR,MNF.MANIFESTDATE,106) AS [Cln Date],
                       GPS.VEHICLE_NO AS [Vehicle No],
                       FORMAT(GPS.LAST_UPDATE_AT,'dd-MMM-yyyy hh:mm:ss tt') AS [Last Update On],
                       GPS.ADDRESS AS Address
                FROM TBLMNFDETAIL MNFDTL WITH(NOLOCK)
                JOIN MNFHEADER MNF WITH(NOLOCK) 
                     ON (ISNULL(MNF.ACK_IND,'N')='N' AND MNFDTL.MNFHDRID=MNF.MNFHDRID)
                JOIN TBLMNFDETAIL MNFDTL2 WITH(NOLOCK) ON (MNFDTL2.DWBNO=MNFDTL.DWBNO)
                JOIN DWB_DATA DWB WITH(NOLOCK) ON (MNFDTL.DWBNO=DWB.DWBNO AND DWB.DELIVERY_TIME IS NULL)
                JOIN FLEETX_GPS_CLN_DATA GPSCLN WITH(NOLOCK)
                     ON (MNF.MNFHDRID=GPSCLN.MNFHDRID AND MNF.LORRYID=GPSCLN.VEHICLE_NO AND GPSCLN.STATUS='Y')
                JOIN FLEETX_GPS_TRACKING_DATA_VIEW GPS ON (GPS.VEHICLE_NO=GPSCLN.VEHICLE_NO)
                GROUP BY MNFDTL.DWBNO,MNF.MNFHDRID,MNF.FROMBRN,MNF.TOBRN,
                         CONVERT(VARCHAR,MNF.MANIFESTDATE,106),GPS.VEHICLE_NO,GPS.LAST_UPDATE_AT,GPS.ADDRESS
                HAVING MNF.MNFHDRID=MAX(MNFDTL2.MNFHDRID)
            )
            SELECT 
                ROW_NUMBER() OVER (ORDER BY DOC.BOOKING_DATE) AS [Sr No],
                DOC.DWBNO,
                DOC.PAYMENT_TYPE,
                DOC.PRODUCT_CODE,
                DOC.BOOKING_DATE,
                DOC.ORIGIN,
                DOC.BRANCH_NAME AS ORIGIN_NAME,
                DOC.STATECODE AS ORG_STATE,
                DOC.DESTINATION,
                DOC.CONSIGNOR_CODE,
                DOC.CONSIGNOR_NAME,
                DOC.CONSIGNEE_CODE,
                DOC.CONSIGNEE_NAME,
                DOC.BILL_CUST_CODE,
                DOC.BILL_CUST_NAME,
                DOC.ACTUALWEIGHT,
                DOC.CHARGABLE_WEIGHT,
                CFT.CFTWT,
                DOC.TOTAL_PCS,
                CASE WHEN CLN1.TOBRN=DOC.DESTINATION THEN CLN1.ACK_DATE ELSE NULL END AS [REACHED AT BRANCH],
                CLN1.TOBRN AS [Cln Destination],
                CASE WHEN CASE WHEN CLN1.TOBRN=DOC.DESTINATION THEN CLN1.ACK_DATE ELSE NULL END IS NULL THEN 0 
                     ELSE DATEDIFF(DAY,
                                   CAST(CASE WHEN CLN1.TOBRN=DOC.DESTINATION THEN CLN1.ACK_DATE ELSE NULL END AS DATE),
                                   CAST(GETDATE() AS date))
                END AS [Reach Days],
                DATEDIFF(DD, DOC.BOOKING_DATE,
                         CASE WHEN CLN1.TOBRN=DOC.DESTINATION THEN CLN1.ACK_DATE ELSE NULL END) AS [TRANSIT DAYS],
                CASE 
                    WHEN DATEDIFF(DD,DOC.BOOKING_DATE,CASE WHEN CLN1.TOBRN=DOC.DESTINATION THEN CLN1.ACK_DATE ELSE NULL END) IS NULL THEN ''
                    WHEN (ISNULL(DATEDIFF(DD,DOC.BOOKING_DATE,
                        CASE WHEN CLN1.TOBRN=DOC.DESTINATION THEN CLN1.ACK_DATE ELSE NULL END),0)-TM.TT_DAYS)=0 THEN 'OK'
                    WHEN (ISNULL(DATEDIFF(DD,DOC.BOOKING_DATE,
                        CASE WHEN CLN1.TOBRN=DOC.DESTINATION THEN CLN1.ACK_DATE ELSE NULL END),0)-TM.TT_DAYS)<0 THEN 
                        CAST(ABS(ISNULL(DATEDIFF(DD,DOC.BOOKING_DATE,
                            CASE WHEN CLN1.TOBRN=DOC.DESTINATION THEN CLN1.ACK_DATE ELSE NULL END),0)-TM.TT_DAYS) AS VARCHAR) + ' Day Early'
                    WHEN (ISNULL(DATEDIFF(DD,DOC.BOOKING_DATE,
                        CASE WHEN CLN1.TOBRN=DOC.DESTINATION THEN CLN1.ACK_DATE ELSE NULL END),0)-TM.TT_DAYS)>0 THEN 
                        CAST((ISNULL(DATEDIFF(DD,DOC.BOOKING_DATE,
                            CASE WHEN CLN1.TOBRN=DOC.DESTINATION THEN CLN1.ACK_DATE ELSE NULL END),0)-TM.TT_DAYS) AS VARCHAR) + ' Day Delay'
                END AS [Early/Delay],
                DOC.InvoiceNo,
                DOC.INVOICE_DATE,
                DOC.ewaybillno,
                DOC.EWB_VALIDUPTO AS EWAY_BILL_VALIDUPTO,
                DOC.Value,
                DOC.ConsignorPartNo,
                DOC.ConsigneePartNo,
                DOC.ItemQty
                {selectClause},
                CASE WHEN DOC.DELIVERY_BRN IS NOT NULL THEN 'NULL' ELSE LOC.LOCATION END AS [Curr Loc.],
                CASE WHEN DOC.DELIVERY_BRN IS NOT NULL 
                          OR DOC.PRODUCT_CODE IN ('WHS','TRAIN','TRA','OC','HC','AIRIN','AIR')
                     THEN 'NULL' 
                     ELSE TRACKING.Address 
                END AS [LIVE Loc.],
                TRACKING.[Last Update On] AS [Status Updated On],
                CASE WHEN DOC.DELIVERY_TIME IS NOT NULL THEN 'Delivered' ELSE LOC.STATUS END AS [Status],
                LOC.LorryId AS VehlNo,
                DOC.ASNNUMBER AS ASN,
                FORMAT(DATEADD(DD,ISNULL(TM.TT_DAYS,0),DOC.BOOKING_DATE),'dd-MMM-yyyy') AS ETA,
                NULL AS GIN,
                CASE WHEN PODLOAD.DWBNO IS NOT NULL THEN 'Y' ELSE 'N' END AS [POD Upload],
                FORMAT(DOC.DELIVERY_TIME,'dd-MMM-yyyy') AS [Dly Dt],
                CNH.SHIPMENT_ID AS [Shipment ID],
                DRS.CLN_NO AS [DRS No.],
                DRS.MANIFEST_DATE AS [DRS Date]
            FROM DOC 
            LEFT JOIN CFT ON (DOC.DWBNO=CFT.DWBNO)
            LEFT JOIN LOC ON (DOC.DWBNO=LOC.Dwbno)
            LEFT JOIN CLN1 ON (DOC.DWBNO=CLN1.DWBNO AND CLN1.R=1)
            LEFT JOIN TRACKING ON (TRACKING.DWBNO=DOC.DWBNO AND TRACKING.Address IS NOT NULL) 
            LEFT JOIN BRANCH_TRANSIT_MASTER TM ON (
                   (DOC.ORIGIN=TM.FROM_BRANCH AND DOC.DESTINATION=TM.TO_BRANCH) 
                OR (DOC.ORIGIN=TM.TO_BRANCH AND DOC.DESTINATION=TM.FROM_BRANCH)
            )
            LEFT JOIN PODUPLOAD PODLOAD WITH (NOLOCK) ON (PODLOAD.DWBNO=DOC.DWBNO)
            LEFT JOIN CNH_SHIPMENT_TRACKING CNH WITH(NOLOCK) ON (DOC.DWBNO=CNH.DWBNO)
            LEFT JOIN DRS ON (DOC.DWBNO=DRS.DWBNO AND DRS.R=1)
            ORDER BY 5,2;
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
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }

                result.Add(row);
            }

            return result;
        }
    }
}
