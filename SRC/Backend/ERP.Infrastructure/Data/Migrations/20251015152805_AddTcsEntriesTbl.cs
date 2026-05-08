using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTcsEntriesTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TcsEntries",
                columns: table => new
                {
                    TcsEntryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TcsNo = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_TcsEntries", x => x.TcsEntryId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TcsEntries");
        }
    }
}
