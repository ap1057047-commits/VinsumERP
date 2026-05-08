using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDocketSeachTbls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MnfHeaderHistories",
                table: "MnfHeaderHistories");

            migrationBuilder.AlterColumn<int>(
                name: "MnfHdrId",
                table: "MnfHeaderHistories",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_MnfHeaderHistories",
                table: "MnfHeaderHistories",
                columns: new[] { "MnfHdrId", "HistoryTimestamp" })
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateTable(
                name: "ChallanForDrs",
                columns: table => new
                {
                    ChallanForDrsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MnfHdrId = table.Column<int>(type: "int", nullable: false),
                    EntryOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EntryBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallanForDrs", x => x.ChallanForDrsId);
                });

            migrationBuilder.CreateTable(
                name: "ConsignmentStickers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DivisionCode = table.Column<int>(type: "int", nullable: false),
                    ConsignmentNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FromBranch = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToBranch = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalPackages = table.Column<int>(type: "int", nullable: true),
                    SerialNo = table.Column<int>(type: "int", nullable: true),
                    AuditDate = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "getdate()"),
                    ConsignmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VehicleNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InScan = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "N"),
                    StickerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OutScan = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "N"),
                    InTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InAuditUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OutTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OutAuditUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManifestId = table.Column<int>(type: "int", nullable: true),
                    ManualScan = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "N"),
                    DrsFlag = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "N"),
                    LoadDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LoadUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnloadDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UnloadUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DrsNo = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsignmentStickers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HubStocks",
                columns: table => new
                {
                    HubStockId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StockType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DwbNo = table.Column<long>(type: "bigint", nullable: true),
                    InDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    In_Time = table.Column<TimeSpan>(type: "time(0)", nullable: true),
                    OutDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Out_Time = table.Column<TimeSpan>(type: "time(0)", nullable: true),
                    OutManifest = table.Column<int>(type: "int", nullable: true),
                    EntryBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntryOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MovedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MovedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BookedPieces = table.Column<long>(type: "bigint", nullable: true),
                    BookedWeight = table.Column<decimal>(type: "decimal(30,2)", nullable: true),
                    ModifiedPieces = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedWeight = table.Column<decimal>(type: "decimal(30,2)", nullable: true),
                    DispatchedPieces = table.Column<long>(type: "bigint", nullable: true),
                    DispatchedWeight = table.Column<decimal>(type: "decimal(30,2)", nullable: true),
                    InManifest = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChallanExistsFlag = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RackId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PalletId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HubStocks", x => x.HubStockId);
                });

            migrationBuilder.CreateTable(
                name: "PartChallanReceives",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DwbNo = table.Column<int>(type: "int", nullable: false),
                    ManifestNo = table.Column<int>(type: "int", nullable: true),
                    ManifestFromBranch = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManifestToBranch = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortPieces = table.Column<int>(type: "int", nullable: false),
                    Used = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartChallanReceives", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConsignmentStickers_StickerId",
                table: "ConsignmentStickers",
                column: "StickerId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChallanForDrs");

            migrationBuilder.DropTable(
                name: "ConsignmentStickers");

            migrationBuilder.DropTable(
                name: "HubStocks");

            migrationBuilder.DropTable(
                name: "PartChallanReceives");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MnfHeaderHistories",
                table: "MnfHeaderHistories");

            migrationBuilder.AlterColumn<int>(
                name: "MnfHdrId",
                table: "MnfHeaderHistories",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MnfHeaderHistories",
                table: "MnfHeaderHistories",
                column: "MnfHdrHistoryId");
        }
    }
}
