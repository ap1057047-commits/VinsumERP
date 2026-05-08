using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class TransferTablesRefactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transferout_Detail_TransferoutHeaders_RequestNo",
                table: "Transferout_Detail");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transferout_Detail",
                table: "Transferout_Detail");

            migrationBuilder.RenameTable(
                name: "Transferout_Detail",
                newName: "TransferoutDetails");

            migrationBuilder.RenameIndex(
                name: "IX_Transferout_Detail_RequestNo",
                table: "TransferoutDetails",
                newName: "IX_TransferoutDetails_RequestNo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TransferoutDetails",
                table: "TransferoutDetails",
                column: "TransferoutDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_TransferoutDetails_TransferoutHeaders_RequestNo",
                table: "TransferoutDetails",
                column: "RequestNo",
                principalTable: "TransferoutHeaders",
                principalColumn: "RequestNo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransferoutDetails_TransferoutHeaders_RequestNo",
                table: "TransferoutDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TransferoutDetails",
                table: "TransferoutDetails");

            migrationBuilder.RenameTable(
                name: "TransferoutDetails",
                newName: "Transferout_Detail");

            migrationBuilder.RenameIndex(
                name: "IX_TransferoutDetails_RequestNo",
                table: "Transferout_Detail",
                newName: "IX_Transferout_Detail_RequestNo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transferout_Detail",
                table: "Transferout_Detail",
                column: "TransferoutDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transferout_Detail_TransferoutHeaders_RequestNo",
                table: "Transferout_Detail",
                column: "RequestNo",
                principalTable: "TransferoutHeaders",
                principalColumn: "RequestNo");
        }
    }
}
