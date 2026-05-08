using ERP.Application.DTOs;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class SearchDocketQueryHandler : IRequestHandler<SearchDocketQuery, SearchDocketResult>
    {
        private readonly ERPContext _context;

        public SearchDocketQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<SearchDocketResult> Handle(
            SearchDocketQuery request,
            CancellationToken cancellationToken)
        {
            var result = new SearchDocketResult();

            // --- 0. Initial Client-Side Validations (Implemented as server-side pre-checks) ---
            if (!DateTime.TryParse(request.DateSelected, out DateTime manifestDate))
            {
                result.IsValid = false;
                result.Message = "Validation: Select Date !";
                return result;
            }
            if (string.IsNullOrEmpty(request.VehicleNo))
            {
                result.IsValid = false;
                result.Message = "Validation: Enter Vehicle No !";
                return result;
            }

            // EF Core Transaction to mimic strConnection.TransactionBegin()
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var vehicleNoParam = new SqlParameter("@VehicleNo", request.VehicleNo);
                var docketNoParam = new SqlParameter("@DocketNo", request.DocketSearchText);
                var branchParam = new SqlParameter("@Branch", request.CurrentBranch);
                var manifestDateParam = new SqlParameter("@ManifestDate", request.DateSelected);

                // --- 1. Fleet/TCS Selection Validation ---
                string checkFleetExpenseSql = @"SELECT DISTINCT TOP 1 VEHICLE_NO FROM FLEET_EXPENSE_MASTER WHERE VEHICLE_NO=@VehicleNo";
                bool isFleetManaged = await _context.Database
                    .SqlQueryRaw<string>(checkFleetExpenseSql, vehicleNoParam)
                    .AnyAsync(cancellationToken);

                if (isFleetManaged && string.IsNullOrEmpty(request.FleetNoSelected))
                {
                    result.IsValid = false;
                    result.Message = "Validation: Please SELECT FLEET_NO !";
                    await transaction.RollbackAsync(cancellationToken);
                    return result;
                }
                else if (!isFleetManaged && request.VehicleNo != "DATATRANSFER" && request.VehicleNo != "SELF" && string.IsNullOrEmpty(request.FleetNoSelected))
                {
                    result.IsValid = false;
                    result.Message = "Validation: Please SELECT TCS No !";
                    await transaction.RollbackAsync(cancellationToken);
                    return result;
                }

                // --- 2. Supplementary Challan Pending Check (PARTCHALLANRECEIVE) ---
                string partChallanPendingSql = @"SELECT COUNT(1) FROM PARTCHALLANRECEIVE WHERE DWBNO=@DocketNo";
                var partChallan = await _context.Database
                    .SqlQueryRaw<int>(partChallanPendingSql, docketNoParam)
                    .ToListAsync(cancellationToken);

                if (partChallan.Any() && partChallan.First() > 0)
                {
                    result.IsValid = false;
                    result.Message = "Validation: Docket Pending for Supplementary Challan !";
                    await transaction.RollbackAsync(cancellationToken);
                    return result;
                }

                // --- 3. Supplementary Challan Receiving Pending Check (MNFHEADER, TBLMNFDETAIL) ---
                string supChallanReceivingPendingSql = @"
                    SELECT COUNT(DISTINCT B.DWBNO)
                    FROM MNFHEADER A
                    JOIN TBLMNFDETAIL B ON (A.MNFHDRID=B.MNFHDRID) 
                    WHERE A.MANIFESTTYPE='SC'
                    AND A.Ack_Ind='N'
                    AND B.Dwbno=@DocketNo";
                var supChallanReceiving = await _context.Database
                    .SqlQueryRaw<int>(supChallanReceivingPendingSql, docketNoParam)
                    .ToListAsync(cancellationToken);

                if (supChallanReceiving.Any() && supChallanReceiving.First() > 0)
                {
                    result.IsValid = false;
                    result.Message = "Validation: Docket Pending for receiving of Supplementary Challan !";
                    await transaction.RollbackAsync(cancellationToken);
                    return result;
                }

                // --- 4. Vehicle Registration Check (VehicleMasters) ---
                string vehicleActiveCheckSql = @"
                    select TOP 1 Vehicle_no 
                    from vehicle_master
                    where isactive IN('Y','A')
                    and status='Active'
                    and Vehicle_no=@VehicleNo";

                bool isVehicleActive = await _context.Database
                    .SqlQueryRaw<string>(vehicleActiveCheckSql, vehicleNoParam)
                    .AnyAsync(cancellationToken);

                if (!isVehicleActive)
                {
                    result.IsValid = false;
                    result.Message = "Validation: Vehicle Not Registered !";
                    await transaction.RollbackAsync(cancellationToken);
                    return result;
                }

                // --- 5. Freight-On-Delivery (FOD) Check (DwbDatas) ---
                string fodCheckSql = @"
                    SELECT TOP 1 DWBNO
                    FROM DWB_DATA
                    WHERE PAYMENT_TYPE IN ('FOD')
                    AND ISNULL(TOTAL_CHARGE,0)=0
                    AND DWBNO=@DocketNo";

                bool isFodPending = await _context.Database
                    .SqlQueryRaw<string>(fodCheckSql, docketNoParam)
                    .AnyAsync(cancellationToken);

                if (isFodPending)
                {
                    result.IsValid = false;
                    result.Message = "Validation: Freight of this FOD Docket is not updated !";
                    await transaction.RollbackAsync(cancellationToken);
                    return result;
                }

                // --- 6. Service Type Check (DwbDatas) ---
                // The original logic checks if the CASE statement result is NOT 1.
                string serviceTypeCheckSql = @"
                    SELECT TOP 1 
                        CASE
                            WHEN P_SERVICE_TYPE='ISSUE' THEN 1
                            WHEN P_SERVICE_TYPE='TRANSFER' AND P_SERVICE='Packaging' THEN 2
                            WHEN P_SERVICE_TYPE='COLLECTION' THEN 2
                            WHEN P_SERVICE_TYPE='RETURN' THEN 2
                            WHEN P_SERVICE_TYPE='STOCK TRANSFER' THEN 2
                            ELSE 1 
                        END
                        FROM DWB_DATA
                        WHERE DWBNO=@DocketNo";

                var serviceTypeResult = await _context.Database
                    .SqlQueryRaw<int?>(serviceTypeCheckSql, docketNoParam)
                    .ToListAsync(cancellationToken);

                if (serviceTypeResult.Any() && serviceTypeResult.First() != 1)
                {
                    result.IsValid = false;
                    result.Message = "Validation: Can not create Delivery Challan for this Docket !";
                    await transaction.RollbackAsync(cancellationToken);
                    return result;
                }

                // --- 7. FTL (Full Truck Load) Check (DwbDatas, CUSTOMER) ---
                string ftlCheckSql = $@"
                    SELECT TOP 1 D.PRODUCT_CODE AS ProductCode, ISNULL(C.DRS_ALLOW_FLAG, 'N') AS DrsAllowFlag, CAST(D.CONSIGNEE_CODE AS VARCHAR) AS ConsigneeCode
                    FROM DWB_DATA D 
                    LEFT JOIN CUSTOMER C ON (C.CUSTOMER_CODE=CONSIGNEE_CODE) 
                    WHERE D.DWBNO=@DocketNo";

                // We need a custom class or anonymous type to map the results
                var ftlData = await _context.Database
                    .SqlQueryRaw<FtlCheckDto>(ftlCheckSql, docketNoParam)
                    .FirstOrDefaultAsync(cancellationToken);

                if (ftlData != null)
                {
                    result.ConsigneeCode = ftlData.ConsigneeCode;

                    if (ftlData.ProductCode == "FTL" && ftlData.DrsAllowFlag != "Y")
                    {
                        if (request.VehicleNo != "SELF" && request.VehicleNo != "DATATRANSFER" && request.VehicleTypeSelected != "DATATRANSFER")
                        {
                            result.IsValid = false;
                            result.Message = "Validation: You Can not create Delivery Challan for FTL (FULL TRUCK LOAD) Docket You will Create Delivery Challan Only in (SELF) !";
                            await transaction.RollbackAsync(cancellationToken);
                            return result;
                        }
                    }
                }

                // --- 8. Old DRS Closure Validation (Date check is hardcoded in original code) ---
                // Original: if (dt2 >= dt1) where dt1 = 27-07-2022
                if (DateTime.Today >= new DateTime(2022, 07, 27))
                {
                    string oldDrsCheckSql = $@"
                        select TOP 6 MnfHdrId
                        from MnfHeader
                        where ManifestType='DC' 
                        and ManifestDate<FORMAT(GETDATE()-3,'ddMMMyyyy')
                        and @Branch IN(FromBrn, ToBrn)
                        and Ack_Date is null
                        and MnfHdrId not in (select mnfhdrid from CLN_FOR_DRS)";

                    var pendingDrs = await _context.Database
                        .SqlQueryRaw<int>(oldDrsCheckSql, branchParam)
                        .ToListAsync(cancellationToken);

                    if (pendingDrs.Count > 0)
                    {
                        result.IsValid = false;
                        if (pendingDrs.Count > 5)
                        {
                            result.Message = $"Validation: {pendingDrs.Count} DRS Not Closed By Your Branch, Please close Them First !!";
                        }
                        else
                        {
                            result.Message = $"Validation: DRS No:{string.Join(",", pendingDrs)} Not Closed By Your Branch, Please close Them First !!";
                        }
                        await transaction.RollbackAsync(cancellationToken);
                        return result;
                    }
                }

                // --- 9. Sticker Scan Check (ConsignmentStickers) ---
                string stickerScanCheckSql = @"
                    select ISNULL(TOT_PKGS,0) - isnull(count(*),0) A
                    From CT_CNS_STICKER
                    where (DRS_FLAG IS NULL OR DRS_FLAG <> 'Y')
                    AND UNLOAD_DATE IS NOT NULL
                    AND FROM_BRANCH='CCP'
                    AND CNS_NO =@DocketNo
                    GROUP BY TOT_PKGS";

                // The original code uses a hardcoded FROM_BRANCH='CCP', which is preserved.
                var ttlPkgsDifference = await _context.Database
                    .SqlQueryRaw<int?>(stickerScanCheckSql, docketNoParam)
                    .ToListAsync(cancellationToken);

                if (ttlPkgsDifference.Any() && ttlPkgsDifference.First() != 0)
                {
                    result.IsValid = false;
                    result.Message = $"Validation: Please first scan the barcode After You Will Be Create DRS of this Docket:- {request.DocketSearchText} !";
                    await transaction.RollbackAsync(cancellationToken);
                    return result;
                }

                // --- 10. Consignee Check and Conditional Logic (101495, 105836, 106890) ---

                // This section of the original code dynamically builds a DataTable (`datat`)
                // using existing `gvDocketNo` rows *and* the new docket search result.
                // Since the API is stateless, we assume the client sends the existing grid data (`dktList`)
                // or this query is only for the new docket, and the client manages the accumulation.
                // We will only retrieve the new docket's data.

                string finalDocketQuery = "";
                // Hardcoded branch check is preserved. 'FBD' appears to be lblFromBranch.Text.Trim()
                if (ftlData?.ConsigneeCode == "101495" || ftlData?.ConsigneeCode == "105836" || ftlData?.ConsigneeCode == "106890")
                {
                    if (request.CurrentBranch == "FBD")
                    {
                        // Special Sticker Scan Check (ConsignmentStickers) for FBD/Specific Consignees
                        string fbdStickerCheckSql = @"
                            select isnull(count(*),0) A
                            From CT_CNS_STICKER
                            where OUT_SCAN='N'
                            AND MNF_ID IS NULL
                            AND CNS_NO=@DocketNo";

                        int stickerOutScanCount = await _context.Database
                            .SqlQueryRaw<int>(fbdStickerCheckSql, docketNoParam)
                            .FirstOrDefaultAsync(cancellationToken);

                        if (stickerOutScanCount != 0)
                        {
                            result.IsValid = false;
                            result.Message = $"Validation: Please first scan the barcode After You Will Be Create new DRS of this Docket:- {request.DocketSearchText} !";
                            await transaction.RollbackAsync(cancellationToken);
                            return result;
                        }

                        // Special Docket Retrieval Query for FBD/Specific Consignees
                        finalDocketQuery = $@"
                            select DISTINCT 
                                DD.DWBNO,DD.ORIGIN,DD.DESTINATION,
                                (select CUSTOMER_NAME from Customer where CUSTOMER_CODE=SHIPPER_CODE) as 'Consignor',
                                (select CUSTOMER_NAME from Customer where CUSTOMER_CODE=CONSIGNEE_CODE) as 'Consignee',
                                (select count(*) From CT_CNS_STICKER where out_scan='Y' AND CNS_NO=DD.DWBNO AND VEHICLE_NO IS NOT NULL AND MNF_ID IS NULL) AS TotalPieces,
                                cast(DD.ACTUALWEIGHT/DD.TOTAL_PCS *(select count(*) From CT_CNS_STICKER where out_scan='Y' AND CNS_NO=DD.DWBNO AND VEHICLE_NO IS NOT NULL AND MNF_ID IS NULL) as decimal(18,2)) as ACTUALWEIGHT
                            from DWB_DATA as DD 
                            left join HubStock as HS on (DD.DWBNO=HS.Dwbno)
                            where (HS.Location=@Branch OR HS.Location='V'+@Branch) 
                            and DD.DWBNO=@DocketNo
                            and ISNULL(HS.CLN_Exists_Flag, 'N')!='Y'
                            and (HS.Out_Date is null or HS.Out_Date='1900-01-01')
                            AND (select count(*) From CT_CNS_STICKER where out_scan='Y' AND CNS_NO=DD.DWBNO AND VEHICLE_NO IS NOT NULL AND MNF_ID IS NULL) <>0
                            and ((@Branch in (select Branch_code from branch_master where AreaOffice=(select AreaOffice from branch_master where Branch_code=DD.DESTINATION)))
                            or (DD.origin=@Branch and DD.PRODUCT_CODE='FTL'))";

                        // Info check (only if the logic above passed)
                        string hubStockManifestCheckSql = $@"
                            select distinct TOP 1 out_manifest 
                            FROM HubStock
                            where (Location=@Branch OR Location='V'+@Branch)
                            and Dwbno =@DocketNo
                            order by out_manifest desc";

                        var hubManifests = await _context.Database
                            .SqlQueryRaw<string>(hubStockManifestCheckSql, branchParam, docketNoParam)
                            .ToListAsync(cancellationToken);

                        // The original logic checks for > 1 row, but only processes row 0 if it has data.
                        // Since we are fetching TOP 2, having > 1 means there is history.
                        if (hubManifests.Count > 0)
                        {
                            string manifestNo = hubManifests[0];
                            result.Message = $"Info: DRS No:{manifestNo} Already Prepare for this Docket";
                            // NOTE: Original code does not 'return' here, it just sets a message.
                        }
                    }
                }
                else
                {
                    // Default Docket Retrieval Query
                    finalDocketQuery = $@"
                        select 
                            DD.DWBNO,DD.ORIGIN,DD.DESTINATION,
                            (select CUSTOMER_NAME from Customer where CUSTOMER_CODE=SHIPPER_CODE) as 'Consignor',
                            (select CUSTOMER_NAME from Customer where CUSTOMER_CODE=CONSIGNEE_CODE) as 'Consignee',
                            DD.TOTAL_PCS AS TotalPieces, 
                            DD.ACTUALWEIGHT
                        from DWB_DATA as DD 
                        left join  HubStock as HS on (DD.DWBNO=HS.Dwbno)
                        where (HS.Location=@Branch OR HS.Location='V'+@Branch)
                        and DD.DWBNO=@DocketNo
                        and ISNULL(HS.CLN_Exists_Flag,'N')!='Y'
                        and (HS.Out_Date is null or HS.Out_Date='1900-01-01')
                        and convert(date,isnull(hs.in_date,dd.DWB_DATE))<=@ManifestDate
                        and ((@Branch in (select Branch_code from branch_master where AreaOffice=(select AreaOffice from branch_master where Branch_code=DD.DESTINATION)))
                        or (DD.origin=@Branch and DD.PRODUCT_CODE='FTL'))";

                    // Default check for already prepared DRS (Info/Validation check)
                    string hubStockManifestCheckSql = $@"
                            select distinct TOP 1 out_manifest 
                            FROM HubStock
                            where (Location=@Branch OR Location='V'+@Branch)
                            and Dwbno =@DocketNo 
                            order by out_manifest desc";

                    var hubManifests = await _context.Database
                        .SqlQueryRaw<string>(hubStockManifestCheckSql, branchParam, docketNoParam)
                        .ToListAsync(cancellationToken);

                    if (hubManifests.Count > 0)
                    {
                        string manifestNo = hubManifests[0];
                        result.IsValid = false;
                        result.Message = $"Validation: DRS No:{manifestNo} Already Prepare for this Docket from this Branch under Not-Deliver Category ! Please Contact IT Department !";
                        await transaction.RollbackAsync(cancellationToken);
                        return result;
                    }
                }

                // --- 11. Final Docket Retrieval and Return ---
                var newDocket = await _context.Database
                    .SqlQueryRaw<DocketItemDto>(finalDocketQuery, branchParam, docketNoParam, manifestDateParam)
                    .FirstOrDefaultAsync(cancellationToken);

                if (newDocket != null)
                {
                    // Since the front-end accumulates the data, we only return the new item.
                    result.Dockets.Add(newDocket);
                }
                else
                {
                    if (string.IsNullOrEmpty(result.Message))
                    {
                        result.IsValid = false;
                        result.Message = $"Error : Docket No.={request.DocketSearchText} Not Found !";
                        await transaction.RollbackAsync(cancellationToken);
                        return result;
                    }
                    // If a non-blocking 'Info' message was set (step 10), we allow the request to pass but return the message.
                }

                await transaction.CommitAsync(cancellationToken);

                // Set final UI state flags based on success
                if (result.Dockets.Count > 0)
                {
                    result.ShouldDisableDate = true;
                    result.ShouldEnableSave = true;
                }

                return result;
            }
            catch (Exception ex)
            {
                // Rollback on any generic error
                await transaction.RollbackAsync(cancellationToken);
                result.IsValid = false;
                result.Message = "Error: " + ex.Message;
                return result;
            }
        }
    }
}