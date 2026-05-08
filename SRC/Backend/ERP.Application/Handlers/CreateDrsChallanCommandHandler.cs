using ERP.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Linq;
using ERP.Infrastructure.Data;

public class CreateDrsChallanCommandHandler : IRequestHandler<CreateDrsChallanCommand, CreateDrsChallanResponse>
{
    private readonly ERPContext _context;

    public CreateDrsChallanCommandHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<CreateDrsChallanResponse> Handle(CreateDrsChallanCommand request, CancellationToken cancellationToken)
    {
        // 1. Transaction Start
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        string mnfid = string.Empty;

        try
        {
            // --- Basic Input Validation (from original code) ---
            if (string.IsNullOrWhiteSpace(request.ManifestDateString))
                return ErrorResponse("Validation: Select Date !");
            if (request.DocketItems == null || request.DocketItems.Count == 0)
                return ErrorResponse("Validation: Add Atleast one Docket !");
            if (string.IsNullOrWhiteSpace(request.VehicleType))
                return ErrorResponse("Validation: Please Select Vehicle Type First !");
            if (string.IsNullOrWhiteSpace(request.VehicleNo))
                return ErrorResponse("Validation: Enter Vehicle No !");

            // --- FTL Check (to determine if file upload is required) ---
            string dktList = string.Join(",", request.DocketItems.Select(d => $"'{d.DwbNo}'"));
            string strCheckFTL = $@"SELECT COUNT(1) FROM DWB_DATA WHERE DWBNO IN ({dktList}) AND PRODUCT_CODE<>'FTL'";

            var nonFtlCount = await _context.Database
                .SqlQueryRaw<int>(strCheckFTL)
                .ToListAsync(cancellationToken);
            bool uploadFlag = nonFtlCount.Any() && nonFtlCount.First() > 0;

            // --- Vehicle Type & Registration Validation ---
            string vehicleValidationQuery = GetVehicleValidationQuery(request.VehicleType, request.VehicleNo);

            var vehicleCheck = await _context.Database
                .SqlQueryRaw<string>(vehicleValidationQuery)
                .ToListAsync(cancellationToken);

            if (vehicleCheck.Any() && string.IsNullOrWhiteSpace(vehicleCheck.First()))
            {
                return ErrorResponse("Validation: Vehicle not matched with Selected Vehicle Type !");
            }

            // --- FLEET Check and FleetNo/TCS No Validation ---
            string strQuery1 = $@"SELECT TOP 1 VehicleNo FROM FleetExpenseMasters WHERE VehicleNo='{request.VehicleNo}'";
            var fleetCheck = await _context.Database
                .SqlQueryRaw<string>(strQuery1)
                .ToListAsync(cancellationToken);

            if (fleetCheck.Any() && !string.IsNullOrWhiteSpace(fleetCheck.First())) // Vehicle is in FleetExpenseMasters
            {
                if (string.IsNullOrWhiteSpace(request.FleetNo))
                    return ErrorResponse("Validation: Please SELECT FLEET_NO !");
            }
            else // Vehicle not in FleetExpenseMasters
            {
                if (request.VehicleNo != "DATATRANSFER" && request.VehicleNo != "SELF")
                {
                    if (string.IsNullOrWhiteSpace(request.FleetNo))
                        return ErrorResponse("Validation: Please SELECT TCS No !");
                }
            }

            // --- Location Validation ---
            if (request.Location.Length <= 15)
                return ErrorResponse("Validation: Location Character length must be Minimum 15 characters!");

            if (!LocationValidationHelper.IsOK(request.Location))
                return ErrorResponse("Validation: Repeated Character or repeated space are not allowed Please check !");

            // --- Opening Kilometer Validation ---
            if (request.VehicleType != "OWN" && request.VehicleType != "DATATRANSFER")
            {
                if (string.IsNullOrWhiteSpace(request.OpeningKm))
                    return ErrorResponse("Validation: Enter Opening Kilometers !");
            }

            // --- File Upload Validation (TODO) ---
            if (uploadFlag)
            {
                // TODO: Implement file upload logic here, including checking if a file was uploaded.
                // The original code checked: if (!fileUpload.HasFile) return error...
            }

            // --- Kilometer Validation ---
            if (!string.IsNullOrWhiteSpace(request.Kilometer) && int.TryParse(request.Kilometer, out int kilometerValue) && kilometerValue <= 0)
            {
                return ErrorResponse("Validation :Please Kilometer should Be More Than 0 KM !!");
            }

            // --- Final Vehicle Registration Check (redundant, but kept for fidelity) ---
            string finalVehicleCheck = $@"select VehicleNo from VehicleMasters where IsActive IN('Y','A') and Status='Active' and VehicleNo='{request.VehicleNo}'";
            var finalVehicleResult = await _context.Database
                .SqlQueryRaw<string>(finalVehicleCheck)
                .ToListAsync(cancellationToken);

            if (finalVehicleResult.Any() && string.IsNullOrWhiteSpace(finalVehicleResult.First()))
                return ErrorResponse("Validation: Vehicle Not Registered !");

            // --- Total Pcs Check (First Docket Service Type Check) ---
            if (request.FirstDocketPService != "Packaging" && request.TotalPcs == 0)
            {
                return ErrorResponse("Validation: Please Select Atleast One Docket !");
            }

            // --- MnfDetail and HubStocks Check (Pre-DML check) ---
            string mnfDetailError = await MnfDetailAndStockCheckAsync(request);
            if (!string.IsNullOrEmpty(mnfDetailError))
            {
                return ErrorResponse($"Error: Error in DWNBO {mnfDetailError}");
            }

            // --- Insert MnfHeaders and get new MnfHdrId ---
            string openKm = request.OpeningKm == "00.00" ? "0" : request.OpeningKm;
            string totalWt = request.TotalWeight.ToString(CultureInfo.InvariantCulture);
            string totalPcs = request.TotalPcs.ToString();

            string insertQuery = $@"
                INSERT INTO MnfHeader
                (FromBrn, ToBrn, ManifestType, ManifestDate, ManifestPcs
                ,ManifestWeight, Entry_By, Entry_On, Ack_Ind
                ,LorryId ,Mode, Remarks, EWAY_CLN_STATUS, LOCATION,KILOMETER, Opening_km) 
                SELECT '{request.UserBranch}', '{request.UserBranch}', 'DC', '{request.ManifestDateString}',
                    '{totalPcs}', '{totalWt}', '{request.UserCode}', GETDATE(), 'N', '{request.VehicleNo}', 'ROAD',
                    '{request.Remarks}', 'N', '{request.Location}', '{request.Kilometer}', '{openKm}'
                WHERE NOT EXISTS
                    (SELECT 'X'
                        FROM MnfHeader B
                        WHERE  
                        B.FromBrn = '{request.UserBranch}' 
                        AND B.ToBrn = '{request.UserBranch}' 
                        AND B.ManifestType = 'DC' 
                        AND B.ManifestDate = '{request.ManifestDateString}'
                        AND B.ManifestPcs = '{totalPcs}' 
                        AND B.ManifestWeight = '{totalWt}' 
                        AND B.Entry_By = '{request.UserCode}' 
                        AND B.LorryId = '{request.VehicleNo}' 
                        AND B.Mode = 'ROAD' 
                        AND B.Remarks = '{request.Remarks}' 
                        AND B.EWAY_CLN_STATUS = 'N' 
                        AND B.LOCATION = '{request.Location}' 
                        AND B.KILOMETER = '{request.Kilometer}' 
                        AND B.Opening_km = '{openKm}'
                        AND ABS(DATEDIFF(MINUTE, B.Entry_On, GETDATE())) <= 20
                );
                SELECT @@IDENTITY;
            ";
            // Execute the insert and get the identity
            var mnfidResult = await _context.Database.ExecuteSqlRawAsync(insertQuery, cancellationToken);
            if (mnfidResult > 0)
            {
                mnfid = mnfid = mnfidResult.ToString(); ;
            }
            else
            {
                mnfid = "0";
            }

            if (mnfid == "0" || string.IsNullOrEmpty(mnfid)) // 0 means NOT EXISTS failed (duplicate entry)
            {
                await transaction.RollbackAsync(cancellationToken);
                return ErrorResponse("Error: Duplicate not Allowed !! Challan Already Created Please check Docket");
            }

            // --- DML Operations ---
            await MnfDetailsAsync(mnfid, request, cancellationToken);
            await HubstockAsync(mnfid, request, cancellationToken);
            await UpdateVehicleMasterAsync(request, cancellationToken);
            await UpdateCtCnsStickerAsync(mnfid, request, cancellationToken);

            // --- Update MnfHeaders with Fleet/TCS No (RefNo) ---
            if (!string.IsNullOrWhiteSpace(request.FleetNo))
            {
                string updateRefNoQuery = $@"UPDATE MnfHeader SET refno='{request.FleetNo}',refdate=getdate() WHERE MnfHdrId='{mnfid}'";
                await _context.Database.ExecuteSqlRawAsync(updateRefNoQuery, cancellationToken);
            }

            // 2. Transaction Commit
            await transaction.CommitAsync(cancellationToken);

            return new CreateDrsChallanResponse { IsSuccess = true, ChallanNo = mnfid, Message = "Challan Has Saved Successfully!!" };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return ErrorResponse($"Error :{ex.Message}");
        }
    }

    // Helper to streamline error response creation
    private CreateDrsChallanResponse ErrorResponse(string message)
    {
        return new CreateDrsChallanResponse { IsSuccess = false, Message = message };
    }

    // Equivalent of the complex vehicle validation query logic
    private string GetVehicleValidationQuery(string vehicleType, string vehicleNo)
    {
        if (vehicleType == "MKT")
        {
            return $@"select VEHICLE_NO from vehicle_master where isactive in ('Y','A') and status='Active' AND Vendor_Code IS NULL AND 1=CASE WHEN VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='MKT' THEN 1 ELSE 2 END and VEHICLE_NO NOT IN (SELECT DISTINCT VEHICLE_NO FROM FLEET_EXPENSE_MASTER) and Vehicle_no='{vehicleNo}'";
        }
        else if (vehicleType == "VTB" || vehicleType == "VM" || vehicleType == "VPKG" || vehicleType == "VPKM")
        {
            return $@"DECLARE @CKEY VARCHAR(50)='{vehicleType}';
                    select VEHICLE_NO from vehicle_master where isactive in ('Y','A') and status='Active' AND Vendor_Code IS NOT NULL and Vehicle_no='{vehicleNo}'  
                    AND 1=CASE WHEN @CKEY='VTB' AND (VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='VTB') THEN 1 
                    WHEN @CKEY='VM' AND (VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='VM') THEN 1 
                    WHEN @CKEY='VPKG' AND (VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='VPKG') THEN 1 
                    WHEN @CKEY='VPKM' AND (VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='VPKM') THEN 1 
                    ELSE 2 END ";
        }
        else if (vehicleType == "OWN")
        {
            return $@"select DISTINCT A.VEHICLE_NO from Vehicle_Master A join FLEET_EXPENSE_MASTER B WITH(NOLOCK) ON (A.VEHICLE_NO=B.VEHICLE_NO) where 1=CASE WHEN VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='OWN' THEN 1 ELSE 2 END AND A.Vehicle_no='{vehicleNo}'";
        }
        else if (vehicleType == "DATATRANSFER")
        {
            return $@"select VEHICLE_NO from vehicle_master where isactive in ('Y','A') and status='Active' AND Vendor_Code IS NULL AND 1=CASE WHEN VEHICLE_TYPE IS NULL OR VEHICLE_TYPE='DATATRANSFER' THEN 1 ELSE 2 END and (VEHICLE_NO LIKE '%DATATRANSFER%' OR VEHICLE_NO LIKE '%SELF%') and Vehicle_no='{vehicleNo}'";
        }
        return string.Empty;
    }

    // Equivalent of protected string mnfdetailandstockCheck()
    private async Task<string> MnfDetailAndStockCheckAsync(CreateDrsChallanCommand request)
    {
        foreach (var item in request.DocketItems)
        {
            // Check 1: Exists in MnfDetails with AckInd='N'
            string check1Query = $@"select Dwbno from tblMnfDetail where Ack_Ind='N' and Dwbno='{item.DwbNo}'";
            var check1 = await _context.Database
                .SqlQueryRaw<long?>(check1Query)
                .ToListAsync();
            if (check1.Any() && check1.First() != null)
                return item.DwbNo;

            // Check 2: Exists in HubStocks with OutManifest is null and correct location
            string check2Query = $@"select Dwbno from HubStock where Out_Manifest is null and (location='{request.UserBranch}' OR location='V{request.UserBranch}') and Dwbno='{item.DwbNo}'";
            var check2 = await _context.Database
                .SqlQueryRaw<long?>(check2Query)
                .ToListAsync();
            if (check2.Any() && check2.First() == null)
                return item.DwbNo;
        }
        return string.Empty;
    }

    // Equivalent of protected void mnfdetails(string MnfHdrId)
    private async Task MnfDetailsAsync(string mnfHdrId, CreateDrsChallanCommand request, CancellationToken cancellationToken)
    {
        var bulkInserts = new StringBuilder();

        foreach (var item in request.DocketItems)
        {
            bulkInserts.AppendLine($@"
                insert into tblMnfDetail (MnfHdrId,Dwbno,FromBranch,ToBrn,pcs,weight,Ack_Ind,Created_By, Created_On,EWAY_CLN_STATUS)
                values('{mnfHdrId}','{item.DwbNo}', '{item.Origin}', '{item.Destination}','{item.Pcs}','{item.Weight.ToString(CultureInfo.InvariantCulture)}','N','{request.UserCode}', getdate(),'N');");
        }

        if (bulkInserts.Length > 0)
        {
            // NOTE: ExecuteSqlRawAsync is used for DML (INSERT/UPDATE/DELETE)
            await _context.Database.ExecuteSqlRawAsync(bulkInserts.ToString(), cancellationToken);
        }
    }

    // Equivalent of protected void Hubstock(string mnfno)
    private async Task HubstockAsync(string mnfno, CreateDrsChallanCommand request, CancellationToken cancellationToken)
    {
        var bulkUpdates = new StringBuilder();
        string manifestDate = request.ManifestDateString;

        foreach (var item in request.DocketItems)
        {
            // Insert into HubStock_History
            bulkUpdates.AppendLine($@"
                insert into HubStock_History select * from HubStocks where Dwbno='{item.DwbNo}'  and (Out_Date is null or Out_Date='1900-01-01');");

            // Update HubStocks
            bulkUpdates.AppendLine($@"
                update HubStock set Modified_By='{request.UserCode}', Modified_On=getdate(), Out_Date='{manifestDate}', Out_Time=getdate(), Out_Manifest='{mnfno}', Moved_by='{request.UserCode}', Moved_On=getdate(), DispatchedPcs=(select top 1 BookedPcs from HubStock where Dwbno='{item.DwbNo}' order by entry_on desc), DispatchedWeight=(select top 1 BookedWeight from HubStock where Dwbno='{item.DwbNo}' order by entry_on desc) where Dwbno='{item.DwbNo}' and (Out_Date is null or Out_Date='1900-01-01')");
        }

        if (bulkUpdates.Length > 0)
        {
            await _context.Database.ExecuteSqlRawAsync(bulkUpdates.ToString(), cancellationToken);
        }
    }

    // Logic for updating ConsignmentStickers
    private async Task UpdateCtCnsStickerAsync(string mnfid, CreateDrsChallanCommand request, CancellationToken cancellationToken)
    {
        var bulkUpdates = new StringBuilder();

        foreach (var item in request.DocketItems)
        {
            if (item.Origin == "FBD") // Origin check from original C# code
            {
                bulkUpdates.AppendLine($@"
                    UPDATE CT_CNS_STICKER SET MNF_ID='{mnfid}' where OUT_SCAN='Y' AND VEHICLE_NO IS NOT NULL AND MNF_ID IS NULL AND CNS_NO='{item.DwbNo}';");
            }
        }

        if (bulkUpdates.Length > 0)
        {
            await _context.Database.ExecuteSqlRawAsync(bulkUpdates.ToString(), cancellationToken);
        }
    }

    // Logic for updating VehicleMasters
    private async Task UpdateVehicleMasterAsync(CreateDrsChallanCommand request, CancellationToken cancellationToken)
    {
        string updateVehicleQuery = $@"
            update vehicle_Master 
            set Vehicle_Type='{request.VehicleType}',
                Modify_By='{request.UserCode}',
                Modified_date=getdate() 
            where vehicle_no='{request.VehicleNo}' 
            and Vehicle_Type is null";

        await _context.Database.ExecuteSqlRawAsync(updateVehicleQuery, cancellationToken);
    }
}