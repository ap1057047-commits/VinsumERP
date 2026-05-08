using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    internal class GetCustomerPackagingReportHandler : IRequestHandler<GetCustomerPackagingReportQuery, List<PackagingReportDto>>
    {
        private readonly ERPContext _dbContext;

        public GetCustomerPackagingReportHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<PackagingReportDto>> Handle(GetCustomerPackagingReportQuery request, CancellationToken cancellationToken)
        {
            if (request.IsCodeWise)
            {
                string strQuery = @"    
                ;WITH DOC AS (
                    SELECT DISTINCT DWB.DWBNO AS Dwbno, 
                        Format(DWB.ACTUAL_BUILTY_DATE,'dd-MMM-yyyy') AS DwbPostingDate, 
                        FORMAT(DWB.DWB_DATE,'dd-MMM-yyy') AS DwbEffectiveDate,
                        CNOR.CUSTOMER_CODE AS FromCode,
                        CNOR.CUSTOMER_NAME AS FromName,
                        CNEE.CUSTOMER_CODE AS ToCode,
                        CNEE.CUSTOMER_NAME AS ToName,
                        DWB.P_SERVICE_TYPE AS TransactionType,
                        DWB.ORIGIN AS Origin,
                        DWB.DESTINATION AS Destination,
                        RIM.RPE_SYSTEM_ID AS Rpeid,
                        RIM.RPE_ID AS RpeDiscr,
                        RIM.RPE_TYPE AS RpeType,
                        RKM.KIT_SYSTEM_ID AS KitCode,
                        RKM.KIT_TYPE AS KitType,
                        B.QUANTITY AS RpeQty,
                        RIM.MATERIAL_TYPE AS MaterialType,
                        STUFF ((
                            SELECT DISTINCT ' |  ' + CASE 
                                WHEN ISNULL(B.MASTER_KIT_ID,'')='' 
                                THEN CAST(B.PRODUCT_TYPE AS VARCHAR)+' ('+CAST(D.RPE_SYSTEM_ID AS VARCHAR)+') ('+CAST(B.QUANTITY AS VARCHAR)+')' 
                                ELSE CAST(C.KIT_TYPE AS VARCHAR) + '(' + CAST(B.MASTER_KIT_ID AS VARCHAR)+ ')(' + CAST(B.KIT_QTY AS VARCHAR)+ ')' 
                            END
                            FROM DWBPRODUCTDETAIL B
                            LEFT JOIN AXPVINSUM.DBO.RPE_KIT_MASTER C ON (C.KIT_SYSTEM_ID= B.MASTER_KIT_ID )
                            LEFT JOIN AXPVINSUM.DBO.RPE_ID_MASTER D ON (D.RPE_ID= B.KIT_ID )
                            WHERE DWB.DWBNO=B.DWBNO 
                            FOR XML PATH('')), 1,1, '') AS ProductDetail 
                    FROM DWB_DATA DWB
                    JOIN CUSTOMER CNOR ON (DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE)
                    JOIN CUSTOMER CNEE ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
                    JOIN CUSTOMER BILL ON (DWB.BILL_CUSTOMER_CODE=BILL.CUSTOMER_CODE)
                    JOIN DWBPRODUCTDETAIL B ON (DWB.DWBNO=B.DWBNO)
                    JOIN RPE_ID_MASTER RIM ON (RIM.RPE_ID=B.KIT_ID)
                    JOIN RPE_KIT_MASTER RKM ON (RKM.KIT_SYSTEM_ID=B.MASTER_KIT_ID)
                    WHERE DWB.P_SERVICE IN ('Packaging','Both')
                    AND DWB.DWB_DATE BETWEEN @FromDate and @ToDate
                    -- Securely passing CustomerCode as a parameter
                    AND @CustomerCode in (DWB.SHIPPER_CODE,DWB.CONSIGNEE_CODE)
                )
                , CLN AS (
                    SELECT HDR.MNFHDRID,FORMAT(HDR.MANIFESTDATE,'dd-MMM-yyyy')+' '+FORMAT(HDR.ENTRY_ON,'HH:mm') MANIFEST_DATE,HDR.FromBrn,HDR.ToBrn,ISNULL(HDR.LorryId,HDR.Flight_Train_No) VEHICLE_NO,FORMAT(HDR.Ack_EntryDate,'dd-MMM-yyyy HH:mm') RECEIVE_DATE ,DTL.DWBNO,HDR.MANIFESTTYPE
                    FROM TBLMNFDETAIL DTL WITH(NOLOCK) 
                    JOIN MNFHEADER HDR WITH(NOLOCK) ON (HDR.MNFHDRID=DTL.MNFHDRID  AND HDR.LORRYID NOT LIKE '%DATATRANSFER%' AND HDR.LORRYID NOT LIKE '%SELF%')
                    JOIN TBLMNFDETAIL DTL1 WITH(NOLOCK) ON (DTL.DWBNO=DTL1.DWBNO)
                    GROUP BY DTL.MNFHDRID,HDR.MNFHDRID,HDR.MANIFESTDATE,HDR.ENTRY_ON,HDR.FromBrn,HDR.ToBrn,ISNULL(HDR.LorryId,HDR.Flight_Train_No),FORMAT(HDR.Ack_EntryDate,'dd-MMM-yyyy HH:mm'),DTL.DWBNO,HDR.MANIFESTTYPE
                    HAVING DTL.MNFHDRID=MAX(DTL1.MNFHDRID)
                )
                SELECT 
                    DOC.*,
                    CLN.MNFHDRID AS ChallanNo,
                    CLN.MANIFEST_DATE AS ChallanDate,
                    CLN.FromBrn AS ClnFrom,
                    CLN.ToBrn AS ClnTo,
                    CLN.VEHICLE_NO AS VhlNo,
                    CLN.RECEIVE_DATE AS ReceiveDate,
                    CLN.MANIFESTTYPE AS ClnType,
                    CAST(A.DWB_DATE AS DATE) AS DT
                FROM DOC 
                JOIN DWB_DATA A ON (DOC.DWBNO=A.DWBNO) 
                LEFT JOIN CLN ON (DOC.DWBNO=CLN.DWBNO)
                ORDER BY DT";

                var parameters = new[]
                {
            new SqlParameter("@FromDate", request.FromDate),
            new SqlParameter("@ToDate", request.ToDate),
            new SqlParameter("@CustomerCode", request.CustomerCode)
        };

                // Execute raw query and materialize results into the DTO list
                return await _dbContext.Database
                    .SqlQueryRaw<PackagingReportDto>(strQuery, parameters)
                    .ToListAsync(cancellationToken);
            }
            else
            {
                string strQuery = @"
        ;WITH DOC AS (
            SELECT DISTINCT DWB.DWBNO AS Dwbno, 
                Format(DWB.ACTUAL_BUILTY_DATE,'dd-MMM-yyyy') AS DwbPostingDate, 
                FORMAT(DWB.DWB_DATE,'dd-MMM-yyy') AS DwbEffectiveDate,
                CNOR.CUSTOMER_CODE AS FromCode,
                CNOR.CUSTOMER_NAME AS FromName,
                CNEE.CUSTOMER_CODE AS ToCode,
                CNEE.CUSTOMER_NAME AS ToName,
                DWB.P_SERVICE_TYPE AS TransactionType,
                DWB.ORIGIN AS Origin,
                DWB.DESTINATION AS Destination,
                RIM.RPE_SYSTEM_ID AS Rpeid,
                RIM.RPE_ID AS RpeDiscr,
                RIM.RPE_TYPE AS RpeType,
                RKM.KIT_SYSTEM_ID AS KitCode,
                RKM.KIT_TYPE AS KitType,
                B.QUANTITY AS RpeQty,
                RIM.MATERIAL_TYPE AS MaterialType,
                STUFF ((
                    SELECT DISTINCT ' |  ' + CASE WHEN ISNULL(B.MASTER_KIT_ID,'')='' 
                        THEN CAST(B.PRODUCT_TYPE AS VARCHAR)+' ('+CAST(D.RPE_SYSTEM_ID AS VARCHAR)+') ('+CAST(B.QUANTITY AS VARCHAR)+')' 
                        ELSE CAST(C.KIT_TYPE AS VARCHAR) + '(' + CAST(B.MASTER_KIT_ID AS VARCHAR)+ ')(' + CAST(B.KIT_QTY AS VARCHAR)+ ')' 
                    END
                    FROM DWBPRODUCTDETAIL B
                    LEFT JOIN RPE_KIT_MASTER C ON (C.KIT_SYSTEM_ID= B.MASTER_KIT_ID )
                    LEFT JOIN RPE_ID_MASTER D ON (D.RPE_ID= B.KIT_ID )
                    WHERE DWB.DWBNO=B.DWBNO 
                    FOR XML PATH('')), 1,1, '') AS ProductDetail
            FROM DWB_DATA DWB
            JOIN CUSTOMER CNOR ON (DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE)
            JOIN CUSTOMER CNEE ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
            JOIN CUSTOMER BILL ON (DWB.BILL_CUSTOMER_CODE=BILL.CUSTOMER_CODE)
            JOIN DWBPRODUCTDETAIL B ON (DWB.DWBNO=B.DWBNO)
            JOIN RPE_ID_MASTER RIM ON (RIM.RPE_ID=B.KIT_ID)
            JOIN RPE_KIT_MASTER RKM ON (RKM.KIT_SYSTEM_ID=B.MASTER_KIT_ID)
            LEFT JOIN CUSTOMER RTN ON (DWB.RETURN_CUSTOMER_CODE=RTN.CUSTOMER_CODE)
            WHERE DWB.P_SERVICE IN ('Packaging','Both')
            AND DWB.DWB_DATE BETWEEN @FromDate and @ToDate
            -- Replaced string concatenation with secure parameterized subqueries
            AND 1=CASE 
                WHEN dwb.P_SERVICE_TYPE='COLLECTION' AND DWB.RETURN_CUSTOMER_CODE IN (SELECT customer_code FROM customer WHERE pan_number=@PanNumber) THEN 1
                WHEN dwb.P_SERVICE_TYPE='ISSUE' AND DWB.CONSIGNEE_CODE IN (SELECT customer_code FROM customer WHERE pan_number=@PanNumber) THEN 1
                WHEN dwb.P_SERVICE_TYPE='RETURN' AND DWB.RETURN_CUSTOMER_CODE IN (SELECT customer_code FROM customer WHERE pan_number=@PanNumber) THEN 1
                WHEN dwb.P_SERVICE_TYPE='TRANSFER' AND DWB.SHIPPER_CODE IN (SELECT customer_code FROM customer WHERE pan_number=@PanNumber) THEN 1 
                ELSE 0 
            END
        )
        , CLN AS (
            SELECT HDR.MNFHDRID,FORMAT(HDR.MANIFESTDATE,'dd-MMM-yyyy')+' '+FORMAT(HDR.ENTRY_ON,'HH:mm') MANIFEST_DATE,HDR.FromBrn,HDR.ToBrn,ISNULL(HDR.LorryId,HDR.Flight_Train_No) VEHICLE_NO,FORMAT(HDR.Ack_EntryDate,'dd-MMM-yyyy HH:mm') RECEIVE_DATE ,DTL.DWBNO,HDR.MANIFESTTYPE
            FROM TBLMNFDETAIL DTL WITH(NOLOCK) 
            JOIN MNFHEADER HDR WITH(NOLOCK) ON (HDR.MNFHDRID=DTL.MNFHDRID AND HDR.LORRYID NOT LIKE '%DATATRANSFER%' AND HDR.LORRYID NOT LIKE '%SELF%')
            JOIN TBLMNFDETAIL DTL1 WITH(NOLOCK) ON (DTL.DWBNO=DTL1.DWBNO)
            GROUP BY DTL.MNFHDRID,HDR.MNFHDRID,HDR.MANIFESTDATE,HDR.ENTRY_ON,HDR.FromBrn,HDR.ToBrn,ISNULL(HDR.LorryId,HDR.Flight_Train_No),FORMAT(HDR.Ack_EntryDate,'dd-MMM-yyyy HH:mm'),DTL.DWBNO,HDR.MANIFESTTYPE
            HAVING DTL.MNFHDRID=MAX(DTL1.MNFHDRID)
        )
        SELECT 
            DOC.*,
            CLN.MNFHDRID AS ChallanNo,
            CLN.MANIFEST_DATE AS ChallanDate,
            CLN.FromBrn AS ClnFrom,
            CLN.ToBrn AS ClnTo,
            CLN.VEHICLE_NO AS VhlNo,
            CLN.RECEIVE_DATE AS ReceiveDate,
            CLN.MANIFESTTYPE AS ClnType
        FROM DOC 
        JOIN DWB_DATA A ON (DOC.DWBNO=A.DWBNO) 
        LEFT JOIN CLN ON (DOC.DWBNO=CLN.DWBNO)
        ORDER BY A.DWB_DATE";

                var parameters = new[]
                {
                    new SqlParameter("@FromDate", request.FromDate),
                    new SqlParameter("@ToDate", request.ToDate),
                    new SqlParameter("@PanNumber", request.PanNumber)
                };

                return await _dbContext.Database
                    .SqlQueryRaw<PackagingReportDto>(strQuery, parameters)
                    .ToListAsync(cancellationToken);
            }
        }
    }
}
