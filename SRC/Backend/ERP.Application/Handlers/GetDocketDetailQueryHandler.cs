using DocumentFormat.OpenXml.InkML;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

public class GetDocketDetailQueryHandler : IRequestHandler<GetDocketDetailQuery, DocketDetailsResponse>
{
    private readonly ERPContext _context;

    public GetDocketDetailQueryHandler(ERPContext dbContext)
    {
        _context = dbContext;
    }

    public async Task<DocketDetailsResponse> Handle(GetDocketDetailQuery request, CancellationToken cancellationToken)
    {
        var dwbNoParam = new SqlParameter("@dwbno", request.DocketNumber);
        var response = new DocketDetailsResponse();

        // 1. Party Details
        response.CustomerInfo = await _context.Database
            .SqlQueryRaw<CustomerInfoModel>(RawSqlStrings.PartyDetailsSql, dwbNoParam)
            .ToListAsync(cancellationToken);

        // 2. Tracking Summary
        response.DocketDetails = await _context.Database
            .SqlQueryRaw<DocketDetailModel>(RawSqlStrings.TrackingSummarySql, dwbNoParam)
            .ToListAsync(cancellationToken);

        // 3. Manifest History
        response.ChallanHistory = await _context.Database
            .SqlQueryRaw<ChallanHistoryModel>(RawSqlStrings.ManifestHistorySql, dwbNoParam)
            .ToListAsync(cancellationToken);

        // 4. Delivery Manifest History
        response.DeliveryChallan = await _context.Database
            .SqlQueryRaw<DeliveryChallanModel>(RawSqlStrings.DeliveryManifestHistorySql, dwbNoParam)
            .ToListAsync(cancellationToken);

        // 5. Item Details
        response.ItemDetails = await _context.Database
            .SqlQueryRaw<ItemDetailDto>(RawSqlStrings.ItemDetailsSql, dwbNoParam)
            .ToListAsync(cancellationToken);

        // 6. Charge Details
        response.Charges = await _context.Database
            .SqlQueryRaw<ChargesDetailDto>(RawSqlStrings.ChargeDetailsSql, dwbNoParam)
            .ToListAsync(cancellationToken);

        // 7. Billing Details
        response.BillingDetails = await _context.Database
            .SqlQueryRaw<BillingDetailDto>(RawSqlStrings.BillingDetailsSql, dwbNoParam)
            .ToListAsync(cancellationToken);

        // 8. POD/COD Dispatch
        response.PodCodDispatches = await _context.Database
            .SqlQueryRaw<PodCodDispatchDto>(RawSqlStrings.PodCodDispatchSql, dwbNoParam)
            .ToListAsync(cancellationToken);

        // 9. Current Vehicle GPS
        response.CurrentVehicleGps = await _context.Database
            .SqlQueryRaw<CurrentVehicleGpsDto>(RawSqlStrings.CurrentVehicleGpsSql, dwbNoParam)
            .ToListAsync(cancellationToken);

        // 10. Kit Product Details
        response.KitProductDetails = await _context.Database
            .SqlQueryRaw<KitProductDetailDto>(RawSqlStrings.KitProductDetailsSql, dwbNoParam)
            .ToListAsync(cancellationToken);

        // 11. RPE Product Details
        response.RpeProductDetails = await _context.Database
            .SqlQueryRaw<RpeProductDetailDto>(RawSqlStrings.RpeProductDetailsSql, dwbNoParam)
            .ToListAsync(cancellationToken);

        return response;
    }
}

public static class RawSqlStrings
{
    // Query 1: Party Details
    public const string PartyDetailsSql = @"
        SELECT DISTINCT
            CONCAT(sc.CUSTOMER_CODE,' > ',sc.CUSTOMER_NAME) AS Consignor,
            sc.ADDRESS AS ConsignorAddress,
            CONCAT(cc.CUSTOMER_CODE,' > ',cc.CUSTOMER_NAME) AS Consignee,
            cc.ADDRESS AS ConsigneeAddress,
            bc.CUSTOMER_NAME AS BillCustomer,
            bc.ADDRESS AS BillCustomerAddress
        FROM DWB_DATA dd
        JOIN CUSTOMER sc ON (dd.SHIPPER_CODE = sc.CUSTOMER_CODE)
        JOIN CUSTOMER cc ON (dd.CONSIGNEE_CODE = cc.CUSTOMER_CODE)
        JOIN CUSTOMER bc ON (dd.BILL_CUSTOMER_CODE = bc.CUSTOMER_CODE)
        WHERE dd.DWBNO = @dwbno
        UNION
        SELECT DISTINCT
            CONCAT(sc.CUSTOMER_CODE,' > ',sc.CUSTOMER_NAME) AS Consignor,
            sc.ADDRESS AS ConsignorAddress,
            CONCAT(cc.CONSIGNEECODE,' > ',cc.DEALERNAME) AS Consignee,
            cc.DEALERCITY AS ConsigneeAddress,
            bc.CUSTOMER_NAME AS BillCustomer,
            bc.ADDRESS AS BillCustomerAddress
        FROM DWB_DATA dd
        JOIN CUSTOMER sc ON (dd.SHIPPER_CODE = sc.CUSTOMER_CODE)
        JOIN MRTCONSIGNEE cc ON (dd.CONSIGNEE_CODE = cc.CONSIGNEECODE)
        JOIN CUSTOMER bc ON (dd.BILL_CUSTOMER_CODE = bc.CUSTOMER_CODE)
        WHERE dd.DWBNO = @dwbno";

    // Query 2: Tracking Summary (Modified to use @dwbno and proper alias names)
    // CTE logic is included
    public const string TrackingSummarySql = @"
        ;WITH LOC AS (
            SELECT
                CASE WHEN A.OUT_MANIFEST IS NULL THEN A.LOCATION ELSE ISNULL(GPS.ADDRESS,'-') END AS LOCATION,
                A.DWBNO, A.IN_DATE,
                CASE
                    WHEN A.OUT_MANIFEST IS NULL THEN 'At Rest'
                    WHEN A.OUT_MANIFEST IS NOT NULL AND MNF.MANIFESTTYPE = 'DC' THEN 'Out For Delivery'
                    ELSE 'Intransit'
                END AS STATUS
            FROM HUBSTOCK A WITH (NOLOCK)
            JOIN DWB_DATA DWB WITH (NOLOCK) ON (A.DWBNO = DWB.DWBNO AND DWB.DWBNO = @dwbno)
            JOIN HUBSTOCK B WITH (NOLOCK) ON (A.DWBNO = B.DWBNO)
            LEFT JOIN MNFHEADER MNF WITH (NOLOCK) ON (A.OUT_MANIFEST = MNF.MNFHDRID)
            LEFT JOIN FLEETX_GPS_TRACKING_DATA_VIEW GPS ON (GPS.VEHICLE_NO = MNF.LORRYID)
            GROUP BY A.DWBNO, A.OUT_MANIFEST, A.LOCATION, A.ENTRY_ON, MNF.MANIFESTTYPE, A.IN_DATE, GPS.ADDRESS
            HAVING A.ENTRY_ON = MAX(B.ENTRY_ON)
        )
        SELECT
            'VS' + CAST(DD.DWBNO AS VARCHAR) AS DwbNo,
            CONVERT(VARCHAR, DWB_DATE, 106) AS DwbDate,
            CONVERT(VARCHAR, ACTUAL_BUILTY_DATE, 106) AS ActualBuiltyDate,
            ORIGIN, DESTINATION, PAYMENT_TYPE as PaymentType, PRODUCT_CODE as ProductCode, P_SERVICE as PService, P_SERVICE_TYPE as PServiceType,
            c.CUSTOMER_NAME AS CustomerName,
            Material, ACTUALWEIGHT, CHARGABLE_WEIGHT as ChargableWeight, COD, TOTAL_PCS as TotalPcs,
            CASE WHEN DD.DELIVERY_BRN IS NOT NULL THEN 'Customer' ELSE LOC.LOCATION END AS CurrLoc,
            CASE
                WHEN DD.DELIVERY_TIME IS NOT NULL THEN 'Delivered'
                WHEN LOC.STATUS = 'At Rest' AND CAST(LOC.In_Date AS DATE) <> CAST(GETDATE() AS DATE) THEN 'At Rest( Since ' + CAST(DATEDIFF(DAY, CAST(LOC.In_Date AS DATE), CAST(GETDATE() AS DATE)) AS VARCHAR) + ' Days)'
                ELSE LOC.STATUS
            END AS Status,
            dd.Remarks,
            (SELECT USERNAME FROM EMPLOYEEMASTER WHERE EMPLID = dd.CREATED_BY) AS CreatedBy,
            (SELECT TOP 1 CAST(HEIGHT AS VARCHAR) + ' x ' + CAST(LENGTH AS VARCHAR) + ' x ' + CAST(BREATH AS VARCHAR) FROM DWBCFTdetail HH WHERE HH.DWBNO = DD.DWBNO) AS Hlb
        FROM DWB_dATA DD
        LEFT JOIN LOC ON (DD.DWBNO = LOC.DWBNO)
        LEFT JOIN Customer AS c ON c.CUSTOMER_CODE = dd.RETURN_CUSTOMER_CODE
        WHERE DD.DWBNO = @dwbno";

    // Query 3: Manifest History
    public const string ManifestHistorySql = @"
        SELECT
            mh.MNFHDRID AS MnfHdrId,
            FORMAT(ManifestDate,'dd-MMM-yyyy')+' '+FORMAT(Entry_On,'HH:mm') AS ManifestDate,
            mh.FromBrn,
            mh.ToBrn,
            CASE
                WHEN ManifestType='PC' THEN 'Pick Up'
                WHEN ManifestType='LC' THEN 'Local'
                WHEN ManifestType='RC' THEN 'Route'
                ELSE ManifestType
            END AS ManifestType,
            Mode,
            ISNULL(LORRYID, Flight_Train_No) AS LorryId,
            REFNO AS RefNo,
            CASE WHEN mh.ACK_IND = 'Y' THEN 'Received' ELSE 'Intransit' END AS Status,
            EMP1.USERNAME AS EntryBy,
            EMP.USERNAME AS ReceivedBy,
            CONVERT(VARCHAR, ACK_DATE) AS ReceiveDate,
            hs.P_PCS AS RecPkgs,
            hs.Remarks,
            (SELECT DE.TOTAL_PCS - DE.RECEIVED_PCS FROM DEPS_ENTRY DE WHERE DE.CHALLAN_NO = mh.MNFHDRID AND DE.DWBNO = hs.DWBNO ) AS ShortPcs
        FROM MNFHEADER mh
        JOIN TBLMNFDETAIL hs ON (mh.MNFHDRID = hs.MNFHDRID)
        LEFT JOIN EMPLOYEEMASTER EMP ON (MH.ACK_BY = EMP.USERCODE)
        LEFT JOIN EMPLOYEEMASTER EMP1 ON (MH.Entry_By = EMP1.USERCODE)
        WHERE ManifestType != 'DC' AND DWBNO = @dwbno
        ORDER BY MNFHDRID DESC";

    // Query 4: Delivery Manifest History
    public const string DeliveryManifestHistorySql = @"
        SELECT
            mh.MNFHDRID AS MnfHdrId,
            FORMAT(ManifestDate,'dd-MMM-yyyy')+' '+FORMAT(Entry_On,'HH:mm') AS ManifestDate,
            FromBrn,
            mh.ToBrn,
            Mode,
            LORRYID AS LorryId,
            REFNO AS RefNo,
            CASE WHEN mh.ACK_IND = 'Y' THEN 'Received' ELSE 'Out For Delivery' END AS Status,
            mh.Ack_EntryDate AS DrsCloseDate,
            (SELECT USERNAME FROM EMPLOYEEMASTER WHERE UserCode = MH.Ack_By) AS ReceivedBy,
            (SELECT USERNAME FROM EMPLOYEEMASTER WHERE UserCode = MH.Entry_By) AS EntryBy,
            CONVERT(VARCHAR, ACK_DATE) AS ReceiveDate,
            hs.Remarks
        FROM MNFHEADER mh
        JOIN TBLMNFDETAIL hs ON (mh.MNFHDRID = HS.MNFHDRID)
        WHERE ManifestType = 'DC' AND DWBNO = @dwbno
        ORDER BY ManifestDate DESC";

    // Query 5: Item Details
    public const string ItemDetailsSql = @"
        SELECT
            A.InvoiceNo,
            CONVERT(VARCHAR, A.Date, 106) AS Date,
            A.EWayBillNo,
            CONVERT(VARCHAR, B.validUpto, 106) AS EWayBillExpDate,
            Value AS Value,
            A.ConsignorPartNo,
            A.ConsigneePartNo,
            A.ItemSkuID AS ItemSkuId,
            A.ItemQty AS Quantity,
            A.PalletID AS PalletId,
            A.Palletqty AS PalletQuantity,
            ASNNUMBER AS AsnNumber,
            A.GRN_NUMBER AS GrnNumber
        FROM DWBItemDetails A
        LEFT JOIN EWayBills B ON (A.EWayBillNo = B.ewbNo)
        WHERE A.Dwbno = @dwbno
        ORDER BY A.Date, A.InvoiceNo";

    // Query 6: Charge Details (PIVOT)
    public const string ChargeDetailsSql = @"
        SELECT DISTINCT
            Freight, DWB, FOV, FOD, Collection, Hamali, Delivery, Misc, [Ess Chg] AS EssChg, Other
        FROM (SELECT DWBNO, ChargeType, ChargeAmount FROM DWBChargesDetails ) AS SourceTable
        PIVOT (
            SUM(ChargeAmount)
            FOR ChargeType IN([Freight], [DWB], [Fov], [Fod], [Collection], [Hamali], [Delivery], [Misc], [Ess Chg], [Other])
        ) AS PivotTable
        WHERE DWBNO = @dwbno";

    // Query 7: Billing Details
    public const string BillingDetailsSql = @"
        SELECT
            bh.GroupInvNumber AS BillNo,
            bh.Branch,
            CONVERT(VARCHAR, bh.InvoiceDate) AS BillDate,
            CASE WHEN bh.Invoice_Type = 'C' THEN 'Cancel' ELSE 'Bill' END AS BillType,
            bh.CustomerCode AS BillCode,
            CustomerName,
            CONVERT(VARCHAR, Submission_Date) AS SubDate,
            FGTH.DOC_NO AS VchNo,
            CONVERT(VARCHAR(11), FGTH.DOC_DATE, 106) AS VchDate
        FROM BILLHEADER bh
        JOIN BILLDETAIL bd ON (bh.GroupInvNumber = bd.GroupInvNumber)
        LEFT OUTER JOIN PaymentAdjustment E ON bh.GROUPINVNUMBER = E.GROUPINVNUMBER
        LEFT OUTER JOIN FIN_GL_TRANS_HEADERS FGTH ON E.BranchCode = FGTH.BRANCH_CODE AND CONVERT(VARCHAR, E.MR_No) = FGTH.DOC_REF AND E.MR_Date = FGTH.DOC_DATE AND FGTH.DOC_TYPE = 'MR'
        WHERE bd.DWBNO = @dwbno";

    // Query 8: POD/COD Dispatch Details
    public const string PodCodDispatchSql = @"
        SELECT
            POD_CODDISPATCH_HEAD.REFERENCENO AS StNo,
            POD_CODDISPATCH_HEAD.Type,
            CAST(CREATEDDATE AS VARCHAR) AS StDt,
            DispatchBranch AS [From],
            DISPATCHTO AS [To],
            CASE
                WHEN DISPATCHMODE = 'C' THEN 'By Courier'
                WHEN DISPATCHMODE = 'D' THEN 'By Docket'
                WHEN DISPATCHMODE IS NULL THEN 'OLD'
                ELSE DISPATCHMODE
            END AS DispatchMode,
            NAME AS DispatchBy,
            CAST(MODIFYDATE AS VARCHAR) AS ReceivedDate,
            VEHICLE_COURIERNO AS CourierDktNo,
            MODIFYBY AS ReceivedBy,
            STATUS,
            POD_CODDISPATCH.REMARKS
        FROM POD_CODDISPATCH_HEAD
        JOIN POD_CODDISPATCH ON ( POD_CODDISPATCH_HEAD.REFERENCENO = POD_CODDISPATCH.REFERENCENO )
        WHERE POD_CODDISPATCH.DOCKETNO = @dwbno
        ORDER BY Type";

    // Query 9: Current Vehicle GPS
    public const string CurrentVehicleGpsSql = @"
        SELECT
            MNF.MNFHDRID AS ClnNo,
            MNF.FROMBRN AS FromBrn,
            MNF.TOBRN AS ToBrn,
            CONVERT(VARCHAR, MNF.MANIFESTDATE, 106) AS ClnDate,
            GPS.VEHICLE_NO AS VehicleNo,
            FORMAT(GPS.LAST_UPDATE_AT, 'dd-MMM-yyyy hh:mm:ss tt') AS LastUpdateOn,
            GPS.ADDRESS AS Address
        FROM TBLMNFDETAIL MNFDTL WITH(NOLOCK)
        JOIN MNFHEADER MNF WITH(NOLOCK) ON (ISNULL(MNF.ACK_IND, 'N') = 'N' AND MNFDTL.MNFHDRID = MNF.MNFHDRID)
        JOIN TBLMNFDETAIL MNFDTL2 WITH(NOLOCK) ON (MNFDTL2.DWBNO = MNFDTL.DWBNO)
        JOIN DWB_DATA DWB WITH(NOLOCK) ON (MNFDTL.DWBNO = DWB.DWBNO AND DWB.DELIVERY_TIME IS NULL)
        JOIN FLEETX_GPS_CLN_DATA GPSCLN WITH(NOLOCK) ON (MNF.MNFHDRID = GPSCLN.MNFHDRID AND MNF.LORRYID = GPSCLN.VEHICLE_NO AND GPSCLN.STATUS = 'Y')
        JOIN FLEETX_GPS_TRACKING_DATA_VIEW GPS ON (GPS.VEHICLE_NO = GPSCLN.VEHICLE_NO)
        WHERE MNFDTL.DWBNO = @dwbno
        GROUP BY MNF.MNFHDRID, MNF.FROMBRN, MNF.TOBRN, CONVERT(VARCHAR, MNF.MANIFESTDATE, 106), GPS.VEHICLE_NO, GPS.LAST_UPDATE_AT, GPS.ADDRESS
        HAVING MNF.MNFHDRID = MAX(MNFDTL2.MNFHDRID)";

    // Query 10: Kit Product Details
    public const string KitProductDetailsSql = @"
        SELECT DISTINCT
            (SELECT TOP 1 B.KIT_TYPE FROM RPE_KIT_MASTER B WHERE A.MASTER_KIT_ID=B.KIT_SYSTEM_ID) AS KitType,
            A.MASTER_KIT_ID AS KitSystemId,
            A.KIT_QTY AS KitQty,
            FM.FLOW_ID AS FlowId,
            FM.PART_NUMBER AS PartNumber,
            FM.PART_NAME AS PartName,
            (A.KIT_QTY*FM.QTY) AS PartQuantity,
            SUM(SHORT) AS Short,
            SUM(EXTRA) AS Extra
        FROM DWBPRODUCTDETAIL A
        JOIN RPE_FLOW_MASTER FM ON (LEFT(RIGHT(A.Flow_Id,6),4)=FM.FLOW_SYSTEM_ID AND FM.FLOW_SYSTEM_PART_ID=RIGHT(A.Flow_Id,2))
        WHERE A.MASTER_KIT_ID IS NOT NULL AND A.MASTER_KIT_ID<>'' AND A.DWBNO=@dwbno
        GROUP BY A.KIT_QTY,A.MASTER_KIT_ID,FM.FLOW_ID,FM.PART_NUMBER,FM.PART_NAME,(A.KIT_QTY*FM.QTY)";

    // Query 11: RPE Product Details
    public const string RpeProductDetailsSql = @"
        SELECT
            A.PRODUCT_TYPE AS ProductType,
            A.KIT_ID AS KitId,
            B.RPE_SYSTEM_ID AS RpeSystemId,
            A.MASTER_KIT_ID AS MasterKitId,
            A.QUANTITY AS Quantity,
            Short, Extra, Remarks
        FROM DWBPRODUCTDETAIL A
        JOIN RPE_ID_MASTER B ON (A.KIT_ID=B.RPE_ID)
        WHERE A.DWBNO=@dwbno";
}