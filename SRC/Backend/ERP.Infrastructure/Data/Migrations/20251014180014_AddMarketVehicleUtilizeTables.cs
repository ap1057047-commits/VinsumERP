using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMarketVehicleUtilizeTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BranchMasters",
                columns: table => new
                {
                    BranchCode = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    SerialNo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id = table.Column<int>(type: "int", nullable: false),
                    BranchName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BranchType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BranchAddress = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    BranchCity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BranchCountry = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BranchPinCode = table.Column<decimal>(type: "decimal(7,0)", nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MobileNo = table.Column<decimal>(type: "decimal(11,0)", nullable: true),
                    BranchFax = table.Column<decimal>(type: "decimal(11,0)", nullable: true),
                    BranchEMail = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ZonalOffice = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    RegionalOffice = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    AreaOffice = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    DocketStartingCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gstin = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    BranchState = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    Zone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Da = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false, defaultValueSql: "('D')"),
                    EWayBillUserId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EWayBillPassword = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BiometricInstalled = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CompanyCode = table.Column<int>(type: "int", nullable: true),
                    ReportingMgrEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    CctvInstalled = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    Division = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NewZone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    DistanceMasterPincode = table.Column<int>(type: "int", nullable: true),
                    BranchIncharge = table.Column<int>(type: "int", nullable: true),
                    ZonalHead = table.Column<int>(type: "int", nullable: true),
                    MahindraZone = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    Ill = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    BranchId = table.Column<int>(type: "int", nullable: true),
                    Latitude = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Longitude = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    WhArea = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true),
                    EWayBillUserIdNew = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BaZoneCode = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    GstinStateCode = table.Column<int>(type: "int", nullable: true),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    OperationalActivityCode = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BranchMasters", x => x.BranchCode);
                });

            migrationBuilder.CreateTable(
                name: "DwbDatas",
                columns: table => new
                {
                    Dwbno = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Dwbid = table.Column<long>(type: "bigint", nullable: true),
                    RefNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DwbDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Origin = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Destination = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    DeliveryArea = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OdaLocation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BillCustomerCode = table.Column<int>(type: "int", nullable: true),
                    ShipperCode = table.Column<int>(type: "int", nullable: true),
                    ConsigneeCode = table.Column<int>(type: "int", nullable: true),
                    ProductCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ServiceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TotalPcs = table.Column<long>(type: "bigint", nullable: true),
                    ActualWeight = table.Column<decimal>(type: "decimal(30,2)", nullable: true),
                    CftWeight = table.Column<decimal>(type: "decimal(30,3)", nullable: true),
                    ChargableWeight = table.Column<decimal>(type: "decimal(30,2)", nullable: true),
                    PaymentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PinCode = table.Column<int>(type: "int", nullable: true),
                    DeliveryType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TotalCharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalDeclaredValue = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    PurmitNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Cod = table.Column<int>(type: "int", nullable: true),
                    Packing = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Material = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Content = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PickupTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    DeliveryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Deleted = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    ServiceMode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BillBrn = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    DeliveryBrn = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    PickupDate = table.Column<DateTime>(type: "date", nullable: true),
                    RateBasis = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    FreightNCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CollectionNCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    DeliveryNCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    StatChargesNCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PodScan = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    PreparedBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    MarkingBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    PackagingReference = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    PService = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PServiceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    KitQty = table.Column<int>(type: "int", nullable: true),
                    ReturnCustomerCode = table.Column<int>(type: "int", nullable: true),
                    OtherTransport = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OtherLrNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SpecialInstruction = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ActualBuiltyDate = table.Column<DateTime>(type: "date", nullable: true),
                    ExpressNCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    IndentNo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CollectionIndentNo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DeliveryIndentNo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RefDwbno = table.Column<int>(type: "int", nullable: true),
                    OriginId = table.Column<int>(type: "int", nullable: true),
                    DestinationId = table.Column<int>(type: "int", nullable: true),
                    BillingBrnId = table.Column<int>(type: "int", nullable: true),
                    DeliveryBrnId = table.Column<int>(type: "int", nullable: true),
                    ActualDlyDate = table.Column<DateTime>(type: "date", nullable: true),
                    Document541 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    DcktImgPath = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DwbDatas", x => x.Dwbno);
                });

            migrationBuilder.CreateTable(
                name: "FleetExpenseMasters",
                columns: table => new
                {
                    VehicleNo = table.Column<string>(type: "nvarchar(15)", nullable: false),
                    ExpenseType = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    TotalExpAmt = table.Column<int>(type: "int", nullable: true),
                    MonthlyExpAmt = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    DailyExpAmt = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "date", nullable: true),
                    EndDate = table.Column<DateTime>(type: "date", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(15)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(15)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BranchFlag = table.Column<string>(type: "varchar(5)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FleetExpenseMasters", x => x.VehicleNo);
                });

            migrationBuilder.CreateTable(
                name: "MnfDetails",
                columns: table => new
                {
                    MnfDtlId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MnfHdrId = table.Column<int>(type: "int", nullable: true),
                    MnfNo = table.Column<int>(type: "int", nullable: true),
                    Dwbno = table.Column<long>(type: "bigint", nullable: true),
                    FromBranch = table.Column<string>(type: "varchar(4)", nullable: false),
                    ToBrn = table.Column<string>(type: "varchar(4)", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(30,2)", nullable: true),
                    Pcs = table.Column<long>(type: "bigint", nullable: true),
                    AckInd = table.Column<string>(type: "char(2)", nullable: false),
                    Remarks = table.Column<string>(type: "varchar(200)", nullable: true),
                    PPcs = table.Column<long>(type: "bigint", nullable: true),
                    PWeight = table.Column<decimal>(type: "decimal(30,2)", nullable: true),
                    Ndr = table.Column<string>(type: "varchar(200)", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(10)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "varchar(10)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PodRemark = table.Column<string>(type: "varchar(5)", nullable: true),
                    EwayClnStatus = table.Column<string>(type: "varchar(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MnfDetails", x => x.MnfDtlId);
                });

            migrationBuilder.CreateTable(
                name: "MnfHeaders",
                columns: table => new
                {
                    MnfHdrId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromBrn = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    MnfNo = table.Column<int>(type: "int", nullable: true),
                    ToBrn = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    ManifestType = table.Column<string>(type: "nchar(50)", nullable: false),
                    ManifestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ManifestPcs = table.Column<long>(type: "bigint", nullable: false),
                    ManifestWeight = table.Column<decimal>(type: "decimal(30,2)", nullable: false),
                    EntryBy = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    EntryOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AckInd = table.Column<string>(type: "char(2)", nullable: false),
                    AckDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AckTime = table.Column<TimeSpan>(type: "time(0)", nullable: true),
                    AckBy = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    AckEntryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LorryId = table.Column<string>(type: "varchar(50)", nullable: true),
                    RefNo = table.Column<int>(type: "int", nullable: true),
                    FlightTrainNo = table.Column<string>(type: "varchar(50)", nullable: true),
                    RefDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepTime = table.Column<TimeSpan>(type: "time(0)", nullable: true),
                    ArvTime = table.Column<TimeSpan>(type: "time(0)", nullable: true),
                    Remarks = table.Column<string>(type: "nchar(100)", nullable: true),
                    RecvRemarks = table.Column<string>(type: "nchar(100)", nullable: true),
                    DriverFltTrainName = table.Column<string>(type: "varchar(50)", nullable: true),
                    DriverFltTrainNumber = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    Mode = table.Column<string>(type: "varchar(50)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "varchar(10)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Awbno = table.Column<string>(type: "varchar(25)", nullable: true),
                    EWayBill = table.Column<string>(type: "varchar(160)", nullable: true),
                    Sealno = table.Column<int>(type: "int", nullable: true),
                    EwayClnStatus = table.Column<string>(type: "char(2)", nullable: true),
                    Location = table.Column<string>(type: "varchar(200)", nullable: true),
                    Kilometer = table.Column<int>(type: "int", nullable: true),
                    ReceivedPod = table.Column<int>(type: "int", nullable: true),
                    PodCollectedBy = table.Column<string>(type: "varchar(10)", nullable: true),
                    UnloadBy = table.Column<string>(type: "varchar(10)", nullable: true),
                    ArrivalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FilePath = table.Column<string>(type: "varchar(50)", nullable: true),
                    TruckDispatchNo = table.Column<int>(type: "int", nullable: true),
                    DrsTallySheetFile = table.Column<string>(type: "varchar(50)", nullable: true),
                    VehicleReachTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    JobStatus = table.Column<string>(type: "varchar(1)", nullable: true),
                    KantaActWt = table.Column<int>(type: "int", nullable: false, defaultValueSql: "((0))"),
                    LeciNumber = table.Column<string>(type: "char(10)", nullable: true),
                    OpeningKm = table.Column<long>(type: "bigint", nullable: true),
                    ClosingKm = table.Column<long>(type: "bigint", nullable: true),
                    LoadingSheetPath = table.Column<string>(type: "varchar(200)", nullable: true),
                    TataOutAckInd = table.Column<string>(type: "char(1)", nullable: false, defaultValueSql: "('N')"),
                    TataOutAckDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TataOutVehicleImg = table.Column<string>(type: "nvarchar(100)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MnfHeaders", x => x.MnfHdrId);
                });

            migrationBuilder.CreateTable(
                name: "TcsEntries",
                columns: table => new
                {
                    TcsNo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Origin = table.Column<string>(type: "varchar(4)", nullable: false),
                    Destination = table.Column<string>(type: "varchar(4)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TcsType = table.Column<string>(type: "varchar(20)", nullable: false),
                    VehicleType = table.Column<string>(type: "varchar(20)", nullable: false),
                    Mode = table.Column<string>(type: "varchar(50)", nullable: false),
                    VehicleNo = table.Column<string>(type: "varchar(250)", nullable: false),
                    DriverName = table.Column<string>(type: "varchar(150)", nullable: true),
                    DriverNo = table.Column<decimal>(type: "numeric(13,0)", nullable: true),
                    OwnerName = table.Column<string>(type: "varchar(250)", nullable: true),
                    OwnerNo = table.Column<string>(type: "varchar(15)", nullable: true),
                    VendorName = table.Column<string>(type: "varchar(950)", nullable: true),
                    VenderCode = table.Column<int>(type: "int", nullable: true),
                    Total = table.Column<int>(type: "int", nullable: true),
                    Advance = table.Column<int>(type: "int", nullable: true),
                    Balance = table.Column<int>(type: "int", nullable: true),
                    VehicleCapacity = table.Column<int>(type: "int", nullable: true),
                    TcsWeight = table.Column<int>(type: "int", nullable: true),
                    TouchingPoint = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(50)", nullable: false),
                    ReceivedBy = table.Column<string>(type: "varchar(50)", nullable: true),
                    CloseBranch = table.Column<string>(type: "varchar(4)", nullable: true),
                    Status = table.Column<string>(type: "varchar(20)", nullable: false, defaultValueSql: "('OPEN')"),
                    RequirementNo = table.Column<int>(type: "int", nullable: true),
                    Remark = table.Column<string>(type: "varchar(max)", nullable: true),
                    LorryHire = table.Column<int>(type: "int", nullable: true),
                    TotalDed = table.Column<int>(type: "int", nullable: true),
                    TotalInc = table.Column<int>(type: "int", nullable: true),
                    Via1 = table.Column<string>(type: "varchar(10)", nullable: true),
                    Via2 = table.Column<string>(type: "varchar(10)", nullable: true),
                    Via3 = table.Column<string>(type: "varchar(10)", nullable: true),
                    Via4 = table.Column<string>(type: "nvarchar(10)", nullable: true),
                    Via5 = table.Column<string>(type: "nvarchar(10)", nullable: true),
                    OldTcsNo = table.Column<string>(type: "varchar(50)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "varchar(10)", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CloseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PayInfo = table.Column<string>(type: "varchar(500)", nullable: true),
                    VendorPan = table.Column<string>(type: "varchar(10)", nullable: true),
                    PrintNo = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((1))"),
                    SealNo = table.Column<string>(type: "nvarchar(10)", nullable: true),
                    WeighbridgeWeight = table.Column<int>(type: "int", nullable: true),
                    RouteNo = table.Column<string>(type: "varchar(50)", nullable: true),
                    LoadType = table.Column<string>(type: "varchar(4)", nullable: true),
                    TcsStatus = table.Column<string>(type: "nvarchar(10)", nullable: true),
                    PaymentType = table.Column<string>(type: "varchar(2)", nullable: true),
                    UpdownTrip = table.Column<string>(type: "char(1)", nullable: true),
                    FleetxJobStatus = table.Column<string>(type: "char(1)", nullable: true),
                    KantaCharge = table.Column<int>(type: "int", nullable: true),
                    KantaWeightSlipPath = table.Column<string>(type: "varchar(500)", nullable: true),
                    TcsCompleateOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeductionAmount = table.Column<double>(type: "float", nullable: true),
                    DeductionRemarks = table.Column<string>(type: "varchar(300)", nullable: true),
                    FinalClosureRemark = table.Column<string>(type: "varchar(500)", nullable: true),
                    AdvancePaymentUtrNo = table.Column<string>(type: "varchar(100)", nullable: true),
                    FinalPaymentUtrNo = table.Column<string>(type: "varchar(100)", nullable: true),
                    UtrUpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UtrUpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TcsEntries", x => x.TcsNo);
                });

            migrationBuilder.CreateTable(
                name: "VehicleMasters",
                columns: table => new
                {
                    VehicleNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SerialNo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id = table.Column<int>(type: "int", nullable: false),
                    VehicleOwnerName = table.Column<string>(type: "nvarchar(35)", maxLength: 35, nullable: true),
                    ChasisNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    OwnerAddress = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    EngineNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    VehicleModel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    VehicleYear = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ActualCapacity = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    CarryingCap = table.Column<int>(type: "int", nullable: true),
                    InsuranceStart = table.Column<DateTime>(type: "date", nullable: true),
                    InsuranceExpiry = table.Column<DateTime>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "date", nullable: true),
                    ModifiedDate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifyBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VendorCode = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    OwnerPanno = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    VehicleSize = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Capacity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VehicleType = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Uom = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    UomRate = table.Column<decimal>(type: "decimal(12,2)", nullable: true),
                    VehicleAssignedTo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValueSql: "('Other')")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleMasters", x => x.VehicleNo);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BranchMasters");

            migrationBuilder.DropTable(
                name: "DwbDatas");

            migrationBuilder.DropTable(
                name: "FleetExpenseMasters");

            migrationBuilder.DropTable(
                name: "MnfDetails");

            migrationBuilder.DropTable(
                name: "MnfHeaders");

            migrationBuilder.DropTable(
                name: "TcsEntries");

            migrationBuilder.DropTable(
                name: "VehicleMasters");
        }
    }
}
