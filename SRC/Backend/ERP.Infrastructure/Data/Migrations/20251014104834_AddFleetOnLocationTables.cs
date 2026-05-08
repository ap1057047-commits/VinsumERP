using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFleetOnLocationTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FleetEntries",
                columns: table => new
                {
                    FleetNo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Origin = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Destination = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FleetDate = table.Column<DateOnly>(type: "date", nullable: true),
                    FleetType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    VehicleNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DriverName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DriverId = table.Column<int>(type: "int", nullable: true),
                    DriverNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TotalAdvance = table.Column<int>(type: "int", nullable: true),
                    Advance = table.Column<int>(type: "int", nullable: true),
                    Balance = table.Column<int>(type: "int", nullable: true),
                    FleetWeight = table.Column<int>(type: "int", nullable: true),
                    StartingKm = table.Column<int>(type: "int", nullable: true),
                    ClosingKm = table.Column<int>(type: "int", nullable: true),
                    Via1 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Via2 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Via3 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Via4 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Via5 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Via6 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Via7 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Via8 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Via9 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Via10 = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FleetStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClosingRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalDed = table.Column<int>(type: "int", nullable: true),
                    TotalInc = table.Column<int>(type: "int", nullable: true),
                    LorryHire = table.Column<int>(type: "int", nullable: true),
                    ReceivedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CloseDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CloseBranch = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PayInfo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PrintNo = table.Column<int>(type: "int", nullable: true),
                    SealNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    WeighbridgeWeight = table.Column<int>(type: "int", nullable: true),
                    RouteNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AdvDieselRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AdvDieselQty = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AdvanceDiesel = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Urea = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Toll = table.Column<int>(type: "int", nullable: true),
                    TollFastag = table.Column<int>(type: "int", nullable: true),
                    Parking = table.Column<int>(type: "int", nullable: true),
                    Permit = table.Column<int>(type: "int", nullable: true),
                    Rto = table.Column<int>(type: "int", nullable: true),
                    DriverExpense = table.Column<int>(type: "int", nullable: true),
                    Loading = table.Column<int>(type: "int", nullable: true),
                    Unloading = table.Column<int>(type: "int", nullable: true),
                    Diesel = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CloseBy = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CloseDateOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MarketRate = table.Column<int>(type: "int", nullable: true),
                    Maintenance = table.Column<int>(type: "int", nullable: true),
                    Fooding = table.Column<int>(type: "int", nullable: true),
                    FinalCloseStatus = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    FinalCloseBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    FinalCloseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RunnedKm = table.Column<int>(type: "int", nullable: true),
                    FleetStartDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinalCloseRemarks = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    KantaWeight = table.Column<int>(type: "int", nullable: true),
                    KantaSlipPath = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    UploadBy = table.Column<int>(type: "int", nullable: true),
                    UploadOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PayMode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    FrightAmt = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FleetEntries", x => x.FleetNo);
                });

            migrationBuilder.CreateTable(
                name: "FleetGpsTrackingData",
                columns: table => new
                {
                    Srno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Dt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AccountId = table.Column<int>(type: "int", nullable: true),
                    VehicleId = table.Column<int>(type: "int", nullable: true),
                    VehicleNo = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    VehicleName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    VehicleMake = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VehicleModel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DriverName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VehicleYear = table.Column<int>(type: "int", nullable: true),
                    GroupId = table.Column<int>(type: "int", nullable: true),
                    DriverId = table.Column<int>(type: "int", nullable: true),
                    FuelType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Speed = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    TotalFuelConsumption = table.Column<decimal>(type: "decimal(9,2)", nullable: true),
                    TotalOdMeter = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(10,8)", nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(11,8)", nullable: true),
                    LastUpdateAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastStatusTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Mileage = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    LastAccOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EngineOnDuration = table.Column<decimal>(type: "decimal(4,2)", nullable: true),
                    CurrentStatus = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VehicleType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FleetGpsTrackingData", x => x.Srno);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FleetEntries");

            migrationBuilder.DropTable(
                name: "FleetGpsTrackingData");
        }
    }
}
