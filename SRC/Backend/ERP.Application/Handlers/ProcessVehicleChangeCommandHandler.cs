using MediatR;
using ERP.Application.Commands;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class ProcessVehicleChangeCommandHandler : IRequestHandler<ProcessVehicleChangeCommand, ProcessVehicleChangeResult>
    {
        private readonly ERPContext _context;

        public ProcessVehicleChangeCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ProcessVehicleChangeResult> Handle(ProcessVehicleChangeCommand request, CancellationToken cancellationToken)
        {
            var result = new ProcessVehicleChangeResult { IsValid = true, OpenKm = "" };
            var vehicleNoParam = new SqlParameter("@VehicleNo", request.VehicleNo);
            var currentBranchParam = new SqlParameter("@CurrentBranch", request.CurrentBranch);

            // --- 1. Fleet Status and Branch Validation (checkfleet & checkchallan) ---
            string checkfleetSql = @"
                SELECT TOP 1 FE.Origin 
                FROM Fleet_entry FE 
                WHERE FE.Fleet_status = 'OPEN' 
                AND NOT EXISTS (
                    Select * From MnfHeader MH 
                    where MH.refno = CONCAT(FE.Fleet_no,'')
                )
                AND FE.VEHICLE_NO = @VehicleNo";

            var fleetOriginList = await _context.Database
                .SqlQueryRaw<string>(checkfleetSql, vehicleNoParam)
                .ToListAsync(cancellationToken);

            if (fleetOriginList.Any())
            {
                var fleetOrigin = fleetOriginList.First();
                // Validation step: Check if the open fleet's origin matches the user's branch
                if (!fleetOrigin.Trim().Equals(request.CurrentBranch, System.StringComparison.OrdinalIgnoreCase))
                {
                    result.IsValid = false;
                    result.ErrorMessage = $"Error: Please create challan from {fleetOrigin} Branch (Vehicle Empty or Load)!";
                    return result;
                }
            }

            // --- 2. Get Last Closing Kilometer & Insert History (str & INSERT) ---
            // Update: MnfHeaders and VehicleMasters column names.
            string kmAndHistorySql = $@"
                -- 1. Get Last Closing Km
                SELECT TOP 1 M.Closing_km AS ClosingKm
                FROM MnfHeader M, vehicle_master V 
                WHERE V.vehicle_no = M.lorryid and 
                    M.manifesttype='DC'
                    AND M.ACK_IND = 'N'
                    AND M.ACK_TIME IS NULL
                    AND ISNULL(V.Vehicle_Type, '0') != 'OWN'
                    AND M.lorryid NOT IN ('DATATRANSFER', 'SELF')
                    AND V.isactive = 'Y'
                    AND M.Lorryid = @VehicleNo
                ORDER BY M.manifestdate desc;
        
                -- 2. Insert into History (Transactional Write)
                INSERT INTO MnfHeader_HISTORY
                SELECT TOP 1 
                    M.MnfHdrId, M.FromBrn, M.MnfNo, M.ToBrn, M.ManifestType, M.ManifestDate, M.ManifestPcs, M.ManifestWeight, M.Entry_By, M.Entry_On, M.Ack_Ind, M.Ack_Date, M.Ack_Time, 
                    M.Ack_By, M.Ack_EntryDate, M.LorryId, M.RefNo, M.Flight_Train_No, M.RefDate, M.Dep_Time, M.Arv_Time, M.Remarks, M.RecvRemarks, M.Driver_Flt_TrainName, M.Driver_Flt_TrainNumber, M.Mode, M.Modified_By, M.Modified_On, M.AWBno,
                    M.e_waybill, M.Sealno, M.EWAY_CLN_STATUS, M.Location, M.Kilometer, M.Received_POD, M.POD_Collected_By, M.Unload_By, M.Arrival_Date, M.File_Path, M.TRUCK_DISPATCH_NO, M.DRS_Tally_Sheet_File, M.Vehicle_Reach_Time, M.JOB_STATUS, M.KANTA_ACT_WT, M.LECI_NUMBER, M.Opening_km, M.Closing_km,M.Loading_sheet_Path,M.tata_out_ack_ind,tata_out_ack_date,tata_out_vehicle_img
                FROM MnfHeader M ,vehicle_master V 
                WHERE V.vehicle_no = M.lorryid and M.manifesttype = 'DC'
                    AND M.ACK_IND='N' 
                    AND M.ACK_TIME IS NULL
                    AND ISNULL(V.Vehicle_Type, '0') != 'OWN' 
                    AND M.lorryid NOT IN ('DATATRANSFER','SELF') 
                    AND V.isactive = 'Y' 
                    AND M.Lorryid = @VehicleNo
                ORDER BY M.manifestdate desc;
        
                -- Use a placeholder to combine result sets (EF Core limitation)
                SELECT 1 AS Placeholder WHERE 1 = 0;";

            // Execute the combined SQL. The first result set (ClosingKm) is what we need.
            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = kmAndHistorySql;
                command.Parameters.Add(vehicleNoParam);

                await _context.Database.OpenConnectionAsync(cancellationToken);
                using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                {
                    // Read the first result set (ClosingKm)
                    if (await reader.ReadAsync(cancellationToken))
                    {
                        // ClosingKm property
                        result.OpenKm = reader.IsDBNull(0) ? string.Empty : reader.GetValue(0).ToString();
                    }
                    // The history insertion is executed when the command runs.
                }
            }


            // --- 3. Check Fleet Expense Master & Conditional Dropdown Fill ---

            // Check if the vehicle is in FleetExpenseMasters (strQuery)
            // Update: VehicleNo -> VehicleNo
            string checkFleetExpenseSql = @"
                SELECT DISTINCT TOP 1 VEHICLE_NO FROM FLEET_EXPENSE_MASTER WHERE VEHICLE_NO= @VehicleNo";

            var isFleetExpense = await _context.Database
                .SqlQueryRaw<string>(checkFleetExpenseSql, vehicleNoParam)
                .AnyAsync(cancellationToken);

            string dropdownQuery = "";

            if (isFleetExpense)
            {
                // Vehicle is Fleet-managed (OWNED/ATTACHED)
                // Update: FLEET_NO -> FleetNo, VehicleNo -> VehicleNo, FLEET_STATUS -> FleetStatus, RECEIVED_BY -> ReceivedBy, CLOSEDATE -> CloseDate, FLEET_ENTRY -> FleetEntries
                result.FleetLabel = "Fleet No:";
                dropdownQuery = @"
                    SELECT TOP 1 CAST(FleetNo AS NVARCHAR(50)) AS Value, CAST(FleetNo AS NVARCHAR(50)) AS Text 
                    FROM FLEET_ENTRY 
                    WHERE VEHICLE_NO = @VehicleNo
                    AND FLEET_STATUS='Open'
                    AND RECEIVED_BY IS NULL
                    AND CAST(GETDATE() AS DATE) BETWEEN fleet_date AND ISNULL(CLOSEDATE, CAST(GETDATE() AS DATE)) 
                    ORDER BY 1 DESC";
            }
            else
            {
                // Vehicle is Market/Vendor managed (MKT/VNDR)
                result.FleetLabel = "TCS No:";

                // Determine VehicleType (strVehiclecheck)
                // Update: VehicleMasters column names (Assuming VendorCode and VehicleNo are still used as-is in the DB)
                string vehicleTypeSql = @"
                    SELECT CASE WHEN Vendor_Code IS NULL THEN 'MKT' ELSE 'VNDR' END Vehicle_type
                    FROM Vehicle_Master
                    WHERE vehicle_no = @VehicleNo";

                var vehicleTypeList = await _context.Database
                    .SqlQueryRaw<string>(vehicleTypeSql, vehicleNoParam)
                    .ToListAsync(cancellationToken);
                if (vehicleTypeList.Any())
                {

                    var vehicleType = vehicleTypeList.First();
                    // Update: TCS_NO -> TcsNo, ORIGIN -> Origin, DESTINATION -> Destination, VehicleNo -> VehicleNo, tcs_type -> TcsType, VehicleType -> VehicleType, Tcs_status -> TcsStatus, RECEIVED_BY -> ReceivedBy, TCS_Entry -> TcsEntries, BranchMasters -> BranchMasters (assumed to be correct), date -> Date, Via1...Via5 are used as-is.
                    if (vehicleType.Equals("MKT", System.StringComparison.OrdinalIgnoreCase))
                    {
                        dropdownQuery = $@"
                        SELECT CAST(TCS_NO AS varchar) AS Value, CAST(TCS_NO AS varchar)+' '+ORIGIN+'-'+DESTINATION+' ('+Vehicle_no+')' AS Text
                        FROM tcs_entry 
                        WHERE (Vehicle_no=@VehicleNo and tcs_type='LC' AND Vehicle_type = 'MO' AND Tcs_status = 'Open' and RECEIVED_BY is null 
                        AND Origin=@CurrentBranch AND Destination=@CurrentBranch)
                        OR (tcs_type = 'TC' AND RECEIVED_BY IS NULL AND Vehicle_no = @VehicleNo
                        AND (@CurrentBranch) IN (Via1, Via2, Via3, Via4, Via5, Origin))
                        ORDER BY 1 DESC";
                    }
                    else if (vehicleType.Equals("VNDR", System.StringComparison.OrdinalIgnoreCase))
                    {
                        dropdownQuery = $@"
                        SELECT CAST(TCS_NO AS varchar) AS Value, CAST(TCS_NO AS varchar)+' '+ORIGIN+'-'+DESTINATION+' ('+Vehicle_no+')' AS Text FROM tcs_entry 
                        WHERE (Vehicle_no = @VehicleNo AND tcs_type = 'LC' AND Vehicle_type = 'VO' AND Tcs_status = 'Open' AND RECEIVED_BY is null 
                        AND (SELECT DISTINCT BM.AreaOffice FROM TCS_Entry TCS JOIN Branch_Master BM ON (BM.Branch_Code=TCS.Origin) WHERE Vehicle_no=@VehicleNo AND tcs_type='LC'  AND TCS_STATUS='OPEN')
                        =(SELECT DISTINCT BM.AreaOffice FROM Branch_Master BM WHERE BM.Branch_Code=@CurrentBranch) AND format(getdate(),'MMM')=format(date,'MMM'))
                        OR (tcs_type='TC' AND RECEIVED_BY IS NULL AND Vehicle_no = @VehicleNo
                        AND (@CurrentBranch) IN (Via1, Via2, Via3, Via4, Via5, Origin))
                        ORDER BY 1 DESC";
                    }
                }
            }

            if (!string.IsNullOrEmpty(dropdownQuery))
            {
                result.DropdownItems = await _context.Database
                    .SqlQueryRaw<FleetOrTCSItem>(dropdownQuery, vehicleNoParam, currentBranchParam)
                    .ToListAsync(cancellationToken);
            }

            return result;
        }
    }
}