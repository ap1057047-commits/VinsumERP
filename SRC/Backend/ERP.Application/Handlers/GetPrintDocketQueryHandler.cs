using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Infrastructure.Data;

public class GetPrintDocketQueryHandler : IRequestHandler<GetPrintDocketQuery, PrintDocketResponse>
{
    private readonly ERPContext _dbContext;

    public GetPrintDocketQueryHandler(ERPContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PrintDocketResponse> Handle(GetPrintDocketQuery request, CancellationToken cancellationToken)
    {
        var response = new PrintDocketResponse();
        var dwbnoParam = new SqlParameter("@Dwbno", request.DocketNumber);

        // QUERY 1: Main Docket Details (Returns a single record)
        string sql1 = $@"
            SELECT 
                DWB.DWBNO AS Dwbno, 
                CONVERT(VARCHAR,DWB.DWB_DATE,106) AS DwbDate, 
                DWB.PRODUCT_CODE AS ProductCode, 
                DWB.TOTAL_PCS AS TotalPcs, 
                DWB.ACTUALWEIGHT AS ActualWeight, 
                DWB.CHARGABLE_WEIGHT AS ChargableWeight, 
                DWB.PAYMENT_TYPE AS PaymentType, 
                DWB.TOTAL_DECLARED_VALUE AS TotalDeclaredValue, 
                DWB.PURMITNO AS Purmitno, 
                DWB.COD AS Cod, 
                DWB.PACKING AS Packing, 
                DWB.MATERIAL AS Material,
                ORGN.BRANCH_NAME AS Origin, 
                DEST.BRANCH_NAME AS Destination,
                CNOR.CUSTOMER_NAME AS Cnor, 
                ISNULL(CNOR.ADDRESS,'') +','+ ISNULL(CNOR.CITY,'')+','+ ISNULL(CNOR.STATE,'')+'-'+ ISNULL(CONVERT(VARCHAR, CNOR.PIN_CODE),'')+','+ ISNULL(CNOR.COUNTRY,'') AS Cnoradd,
                CNOR.GSTIN AS CnorGstin,
                CONVERT(VARCHAR, CNOR.MOBILE_NO1) AS CnorMob,
                CNEE.CUSTOMER_NAME AS Cnee,
                ISNULL(CNEE.ADDRESS,'') +','+ ISNULL(CNEE.CITY,'')+','+ ISNULL(CNEE.STATE,'')+'-'+ ISNULL(CONVERT(VARCHAR, CNEE.PIN_CODE),'')+','+ ISNULL(CNEE.COUNTRY,'') AS Cneeadd,
                CNEE.GSTIN AS CneeGstin,
                CONVERT(VARCHAR, CNEE.MOBILE_NO1) AS CneeMob,
                DWB.SHIPPER_CODE AS ShipperCode,
                DWB.CONSIGNEE_CODE AS ConsigneeCode,
                DWB.P_SERVICE AS PService,
                DWB.OTHER_LRNO AS OtherLrno,
                DWB.OTHER_TRANSPORT AS OtherTransport,
                DWB.SPECIAL_INSTRUCTION AS SpecialInstruction,
                P_SERVICE_TYPE AS PServiceType,
                (SELECT TOP 1 CONCAT(A.LENGTH,'>',A.BREATH,'>',A.HEIGHT) FROM DWBCFTDETAIL A WHERE A.DWBNO=DWB.DWBNO) AS Lbh
            FROM DWB_DATA DWB 
            JOIN BRANCH_MASTER ORGN ON (DWB.ORIGIN=ORGN.BRANCH_CODE)
            JOIN BRANCH_MASTER DEST ON (DWB.DESTINATION=DEST.BRANCH_CODE)
            JOIN CUSTOMER CNOR ON (DWB.SHIPPER_CODE=CNOR.CUSTOMER_CODE)
            JOIN CUSTOMER CNEE ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
            WHERE DWB.DWBNO=@Dwbno";

        response.DocketDetails = await _dbContext.Database
            .SqlQueryRaw<DocketPrintDetailModel>(sql1, dwbnoParam)
            .FirstOrDefaultAsync(cancellationToken);

        if (response.DocketDetails == null)
            return response; // Docket not found

        response.PaymentChecks = new Dictionary<string, bool>
        {
            { "BOD", response.DocketDetails.PaymentType == "BOD" },
            { "FOC", response.DocketDetails.PaymentType == "FOC" },
            { "PAID", response.DocketDetails.PaymentType == "PAID" },
            { "TBB", response.DocketDetails.PaymentType == "TBB" },
            { "ToPay", response.DocketDetails.PaymentType == "FOD" },
            { "G2G", false }
        };

        response.ProductChecks = new Dictionary<string, bool>
        {
            { "Air", response.DocketDetails.ProductCode == "AIR" },
            { "Train", response.DocketDetails.ProductCode == "TRAIN" },
            { "Express", response.DocketDetails.ProductCode == "EXP" },
            { "Road", !(response.DocketDetails.ProductCode == "AIR" || response.DocketDetails.ProductCode == "TRAIN" || response.DocketDetails.ProductCode == "EXP") }
        };

        response.ServiceChecks = new Dictionary<string, bool>
        {
            { "Transportation", response.DocketDetails.PService != "Packaging" },
            { "Packaging", response.DocketDetails.PService != "Transportation" }
        };

        response.ServiceTypeChecks = new Dictionary<string, bool>
        {
            { "Issue", response.DocketDetails.PServiceType == "ISSUE" },
            { "Transfer", response.DocketDetails.PServiceType == "TRANSFER" },
            { "Collection", response.DocketDetails.PServiceType == "COLLECTION" },
            { "Return", response.DocketDetails.PServiceType == "RETURN" },
            { "G2G", response.DocketDetails.PServiceType == "STOCK TRANSFER" }
        };

        // QUERY 2: Invoice Items
        string sql2 = $@"
            SELECT 
                InvoiceNo AS InvoiceNo, 
                FORMAT(Date,'dd-MMM-yyyy') AS Date, 
                ConsigneePartNo AS PartName, 
                ConsignorPartNo AS PartNo, 
                ItemQty AS NoOfPcs, 
                ewaybillno AS Ewaybillno, 
                Value AS ItemValue 
            FROM DWBItemDetails 
            WHERE Dwbno=@Dwbno";

        response.InvoiceItems = await _dbContext.Database
            .SqlQueryRaw<InvoiceItemDetailModel>(sql2, dwbnoParam)
            .ToListAsync(cancellationToken);

        response.AmountInWords = NumberToWordsConverter.NumbersToWords(response?.DocketDetails?.TotalPcs);

        // QUERY 3: Charges/Freight Details
        string sql3 = $@"
            SELECT 
                ChargeDesc AS ChargeDesc, 
                ISNULL(ChargeAmount,0) AS Value 
            FROM (SELECT ChargeID, cm.ChargeDesc FROM ChargesMaster cm WHERE cm.Active='Y' AND cm.ApplicableTo='Docket') cm 
            LEFT JOIN (SELECT ChargeID, ChargeAmount FROM DWBChargesDetails WHERE Dwbno=@Dwbno) dc ON (cm.ChargeID=dc.ChargeID)";

        response.Charges = await _dbContext.Database
            .SqlQueryRaw<ChargeDetailModel>(sql3, dwbnoParam)
            .ToListAsync(cancellationToken);

        // QUERY 4: Packaging/RPE Details (Using the final provided query)
        string sql4 = $@"
            SELECT 
                A.PRODUCT_TYPE AS RpeType,
                A.KIT_ID AS RpeIdKitId,
                A.QUANTITY AS Quantity,
                (SELECT TOP 1 C.PART_NAME FROM RPE_KIT_MASTER B 
                 JOIN RPE_FLOW_MASTER C ON (B.KIT_SYSTEM_ID=C.RPE_KIT_ID AND C.FLOW_ID LIKE '%'+SUBSTRING(A.FLOW_ID,9,100)+'%') 
                 WHERE A.MASTER_KIT_ID=CONVERT(VARCHAR, B.KIT_SYSTEM_ID) ) AS PartName,
                Remarks 
            FROM DWBPRODUCTDETAIL A 
            WHERE A.DWBNO=@Dwbno";

        response.PackagingDetails = await _dbContext.Database
            .SqlQueryRaw<RpeDetailModel>(sql4, dwbnoParam)
            .ToListAsync(cancellationToken);

        return response;
    }
}