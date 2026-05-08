using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class DropDwbDataTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DwbDatas");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DwbDatas",
                columns: table => new
                {
                    Dwbno = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActualBuiltyDate = table.Column<DateTime>(type: "date", nullable: true),
                    ActualDlyDate = table.Column<DateTime>(type: "date", nullable: true),
                    ActualWeight = table.Column<decimal>(type: "decimal(30,2)", nullable: true),
                    BillBrn = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    BillCustomerCode = table.Column<int>(type: "int", nullable: true),
                    BillingBrnId = table.Column<int>(type: "int", nullable: true),
                    CftWeight = table.Column<decimal>(type: "decimal(30,3)", nullable: true),
                    ChargableWeight = table.Column<decimal>(type: "decimal(30,2)", nullable: true),
                    Cod = table.Column<int>(type: "int", nullable: true),
                    CollectionIndentNo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CollectionNCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    ConsigneeCode = table.Column<int>(type: "int", nullable: true),
                    Content = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DcktImgPath = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Deleted = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    DeliveryArea = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DeliveryBrn = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    DeliveryBrnId = table.Column<int>(type: "int", nullable: true),
                    DeliveryIndentNo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DeliveryNCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    DeliveryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeliveryType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Destination = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    DestinationId = table.Column<int>(type: "int", nullable: true),
                    Document541 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DwbDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Dwbid = table.Column<long>(type: "bigint", nullable: true),
                    ExpressNCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    FreightNCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    IndentNo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    KitQty = table.Column<int>(type: "int", nullable: true),
                    MarkingBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Material = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OdaLocation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Origin = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    OriginId = table.Column<int>(type: "int", nullable: true),
                    OtherLrNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OtherTransport = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PService = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PServiceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PackagingReference = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    Packing = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PaymentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PickupDate = table.Column<DateTime>(type: "date", nullable: true),
                    PickupTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    PinCode = table.Column<int>(type: "int", nullable: true),
                    PodScan = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    PreparedBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ProductCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PurmitNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RateBasis = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    RefDwbno = table.Column<int>(type: "int", nullable: true),
                    RefNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ReturnCustomerCode = table.Column<int>(type: "int", nullable: true),
                    ServiceMode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ServiceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ShipperCode = table.Column<int>(type: "int", nullable: true),
                    SpecialInstruction = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    StatChargesNCode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    TotalCharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalDeclaredValue = table.Column<int>(type: "int", nullable: true),
                    TotalPcs = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DwbDatas", x => x.Dwbno);
                });
        }
    }
}
