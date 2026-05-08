using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMnfHistoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MnfHeaderHistories",
                columns: table => new
                {
                    MnfHdrHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MnfHdrId = table.Column<int>(type: "int", nullable: true),
                    HistoryTimestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FromBranch = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MnfNo = table.Column<int>(type: "int", nullable: true),
                    ToBranch = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManifestType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManifestDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManifestPcs = table.Column<long>(type: "bigint", nullable: true),
                    ManifestWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    EntryBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntryOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcknowledgmentIndicator = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcknowledgmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcknowledgmentTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    AcknowledgmentBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcknowledgmentEntryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LorryId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReferenceNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FlightTrainNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReferenceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartureTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    ArrivalTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReceiveRemarks = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DriverFlightTrainName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DriverFlightTrainNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AwbNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EWaybill = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SealNo = table.Column<int>(type: "int", nullable: true),
                    EWayCleanStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kilometer = table.Column<int>(type: "int", nullable: true),
                    ReceivedPod = table.Column<int>(type: "int", nullable: true),
                    PodCollectedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnloadBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ArrivalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TruckDispatchNo = table.Column<int>(type: "int", nullable: true),
                    DrsTallySheetFile = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehicleReachTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    JobStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KantaActualWeight = table.Column<int>(type: "int", nullable: false),
                    LeciNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpeningKm = table.Column<long>(type: "bigint", nullable: true),
                    ClosingKm = table.Column<long>(type: "bigint", nullable: true),
                    LoadingSheetPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TataOutAcknowledgmentIndicator = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TataOutAcknowledgmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TataOutVehicleImage = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MnfHeaderHistories", x => x.MnfHdrHistoryId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MnfHeaderHistories");
        }
    }
}
