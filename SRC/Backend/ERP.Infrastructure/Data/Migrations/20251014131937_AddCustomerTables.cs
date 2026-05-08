using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id = table.Column<int>(type: "int", nullable: false),
                    Branch = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: false),
                    OldCustomerCode = table.Column<int>(type: "int", nullable: true),
                    CustomerName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    PanNumber = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    Gstin = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: true),
                    TaxApplicable = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: false),
                    Address = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    City = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    State = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    PinCode = table.Column<decimal>(type: "numeric(10,0)", nullable: true),
                    Country = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Website = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    DealingPerson1 = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    Email1 = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LandlineNo1 = table.Column<decimal>(type: "numeric(16,0)", nullable: true),
                    MobileNo1 = table.Column<decimal>(type: "numeric(11,0)", nullable: true),
                    DealingPerson2 = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    Email2 = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    LandlineNo2 = table.Column<decimal>(type: "numeric(10,0)", nullable: true),
                    MobileNo2 = table.Column<decimal>(type: "numeric(10,0)", nullable: true),
                    IsActive = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: false),
                    CreatedBy = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BillPartyStatus = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: false),
                    RegStatus = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: true),
                    Cft = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    FcmFlag = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: false),
                    CorpCustCode = table.Column<int>(type: "int", nullable: true),
                    OutstaningMailFlag = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: false),
                    CreditDays = table.Column<int>(type: "int", nullable: true),
                    BillingBase = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    OemFlag = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: true),
                    ControllingBranch = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FirstSufix = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SecondSufix = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RoundFlag = table.Column<string>(type: "char(1)", maxLength: 1, nullable: true),
                    VendorCodeNew = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KamEmplid = table.Column<int>(type: "int", nullable: true),
                    SalesPersonEmplid = table.Column<int>(type: "int", nullable: true),
                    ManagerEmplid = table.Column<int>(type: "int", nullable: true),
                    DrsAllowFlag = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: true),
                    MonthlyContractedValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlyPotentialValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    VndrCode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerCode);
                });

            migrationBuilder.CreateTable(
                name: "CustPortalLogins",
                columns: table => new
                {
                    PortalLoginId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoginId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Pwd = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Valid = table.Column<string>(type: "varchar(1)", maxLength: 1, nullable: true),
                    MobImei = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true),
                    CorpCustCode = table.Column<int>(type: "int", nullable: true),
                    CustName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BranchCode = table.Column<string>(type: "char(4)", maxLength: 4, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustPortalLogins", x => x.PortalLoginId);
                });

            migrationBuilder.CreateTable(
                name: "RpeFlowMasters",
                columns: table => new
                {
                    Srno = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromBranch = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    FromCustomer = table.Column<int>(type: "int", nullable: true),
                    ToBranch = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ToCustomer = table.Column<int>(type: "int", nullable: true),
                    PartNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PartName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AverageWt = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AverageUnit = table.Column<int>(type: "int", nullable: true),
                    MinWt = table.Column<int>(type: "int", nullable: true),
                    MaxWt = table.Column<int>(type: "int", nullable: true),
                    CnorDays = table.Column<int>(type: "int", nullable: true),
                    FwDays = table.Column<int>(type: "int", nullable: true),
                    WhDays = table.Column<int>(type: "int", nullable: true),
                    CneeDays = table.Column<int>(type: "int", nullable: true),
                    ReturnDays = table.Column<int>(type: "int", nullable: true),
                    InventoryCycle = table.Column<int>(type: "int", nullable: true),
                    FlowSystemId = table.Column<int>(type: "int", nullable: false),
                    FlowId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifyBy = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ModifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FlowSystemPartId = table.Column<int>(type: "int", nullable: false),
                    RpeTypeMasterId = table.Column<int>(type: "int", nullable: true),
                    RpeKitId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: true),
                    RpeKitDeployed = table.Column<int>(type: "int", nullable: true),
                    Division = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TgtCnorStock = table.Column<int>(type: "int", nullable: true),
                    TgtFwStock = table.Column<int>(type: "int", nullable: true),
                    TgtWhStock = table.Column<int>(type: "int", nullable: true),
                    TgtCneeStock = table.Column<int>(type: "int", nullable: true),
                    TgtReturnStock = table.Column<int>(type: "int", nullable: true),
                    PerDayTransaction = table.Column<int>(type: "int", nullable: true),
                    IssueBranchDays = table.Column<int>(type: "int", nullable: true),
                    IssueButNotRecivedDays = table.Column<int>(type: "int", nullable: true),
                    ConsignorDays = table.Column<int>(type: "int", nullable: true),
                    ConsignorToWareHouseInTransitDays = table.Column<int>(type: "int", nullable: true),
                    WareHouseDays = table.Column<int>(type: "int", nullable: true),
                    WareHouseToOemInTransitDays = table.Column<int>(type: "int", nullable: true),
                    OemDays = table.Column<int>(type: "int", nullable: true),
                    OemEmptyDays = table.Column<int>(type: "int", nullable: true),
                    CollectionBranchDays = table.Column<int>(type: "int", nullable: true),
                    ReturnIntransitDays = table.Column<int>(type: "int", nullable: true),
                    InventoryCycleNew = table.Column<int>(type: "int", nullable: true),
                    TgtIssueBranchQty = table.Column<int>(type: "int", nullable: true),
                    TgtIssueButNotRecivedQty = table.Column<int>(type: "int", nullable: true),
                    TgtConsignorQty = table.Column<int>(type: "int", nullable: true),
                    TgtConsignorToWareHouseInTransitQty = table.Column<int>(type: "int", nullable: true),
                    TgtWareHouseQty = table.Column<int>(type: "int", nullable: true),
                    TgtWareHouseToOemInTransitQty = table.Column<int>(type: "int", nullable: true),
                    TgtOemQty = table.Column<int>(type: "int", nullable: true),
                    TgtOemEmptyQty = table.Column<int>(type: "int", nullable: true),
                    TgtCollectionBranchQty = table.Column<int>(type: "int", nullable: true),
                    TgtReturnIntransitQty = table.Column<int>(type: "int", nullable: true),
                    PerDatTransaction = table.Column<int>(type: "int", nullable: true),
                    IsWorking = table.Column<string>(type: "char(1)", maxLength: 1, nullable: true),
                    FlowUniqueId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RpeFlowMasters", x => x.Srno);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RpeFlowMasters_FlowId",
                table: "RpeFlowMasters",
                column: "FlowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RpeFlowMasters_FlowSystemId_FlowSystemPartId",
                table: "RpeFlowMasters",
                columns: new[] { "FlowSystemId", "FlowSystemPartId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "CustPortalLogins");

            migrationBuilder.DropTable(
                name: "RpeFlowMasters");
        }
    }
}
