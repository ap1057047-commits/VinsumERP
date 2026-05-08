using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTransferPackagingTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RpeIdMasters",
                columns: table => new
                {
                    RpeMasterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RpeId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RpeType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RpeTypeMasterId = table.Column<int>(type: "int", nullable: false),
                    OuterLength = table.Column<int>(type: "int", nullable: true),
                    OuterBreadth = table.Column<int>(type: "int", nullable: true),
                    OuterHeight = table.Column<int>(type: "int", nullable: true),
                    FoldableLength = table.Column<int>(type: "int", nullable: true),
                    FoldableBreadth = table.Column<int>(type: "int", nullable: true),
                    FoldableHeight = table.Column<int>(type: "int", nullable: true),
                    InnerLength = table.Column<int>(type: "int", nullable: true),
                    InnerBreadth = table.Column<int>(type: "int", nullable: true),
                    InnerHeight = table.Column<int>(type: "int", nullable: true),
                    EmptyWeight = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WeightCapacity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StackLimit = table.Column<int>(type: "int", nullable: true),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InsertPockets = table.Column<int>(type: "int", nullable: true),
                    IdType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RpeSystemId = table.Column<int>(type: "int", nullable: true),
                    MaterialType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HsnCode = table.Column<int>(type: "int", nullable: true),
                    EwayBillValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RpeIdMasters", x => x.RpeMasterId);
                });

            migrationBuilder.CreateTable(
                name: "RpeKitMasters",
                columns: table => new
                {
                    KitMasterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KitType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductTypeMasterId = table.Column<int>(type: "int", nullable: true),
                    RpeId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RpeSystemId = table.Column<int>(type: "int", nullable: true),
                    Qty = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    KitId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    KitSystemId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KitTypeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RpeKitMasters", x => x.KitMasterId);
                });

            migrationBuilder.CreateTable(
                name: "TransferoutHeaders",
                columns: table => new
                {
                    RequestNo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromCustomer = table.Column<int>(type: "int", nullable: true),
                    ToCustomer = table.Column<int>(type: "int", nullable: true),
                    InvoiceNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OnDate = table.Column<DateTime>(type: "date", nullable: true),
                    LrNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TransporterName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RefPoNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransferOutDate = table.Column<DateTime>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferoutHeaders", x => x.RequestNo);
                });

            migrationBuilder.CreateTable(
                name: "Transferout_Detail",
                columns: table => new
                {
                    TransferoutDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestNo = table.Column<int>(type: "int", nullable: true),
                    PartName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FlowId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Qty = table.Column<int>(type: "int", nullable: true),
                    GrnNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GrnDate = table.Column<DateTime>(type: "date", nullable: true),
                    GrnEntryOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transferout_Detail", x => x.TransferoutDetailId);
                    table.ForeignKey(
                        name: "FK_Transferout_Detail_TransferoutHeaders_RequestNo",
                        column: x => x.RequestNo,
                        principalTable: "TransferoutHeaders",
                        principalColumn: "RequestNo");
                });

            migrationBuilder.CreateIndex(
                name: "RPE_ID_MASTER_RPE_ID_UNIQUE",
                table: "RpeIdMasters",
                column: "RpeId",
                unique: true,
                filter: "[RpeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "RPE_ID_MASTER_SYSTEM_ID",
                table: "RpeIdMasters",
                column: "RpeSystemId",
                unique: true,
                filter: "[RpeSystemId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Transferout_Detail_RequestNo",
                table: "Transferout_Detail",
                column: "RequestNo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RpeIdMasters");

            migrationBuilder.DropTable(
                name: "RpeKitMasters");

            migrationBuilder.DropTable(
                name: "Transferout_Detail");

            migrationBuilder.DropTable(
                name: "TransferoutHeaders");
        }
    }
}
