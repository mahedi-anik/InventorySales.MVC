using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventorySales.MVC.Migrations
{
    /// <inheritdoc />
    public partial class ReturnProdcutsQuality : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductQualityId",
                table: "ReturnOrderDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "BillTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNo",
                table: "BillTransactions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ReturnProductQualities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductQuality = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnProductQualities", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReturnOrderDetails_ProductQualityId",
                table: "ReturnOrderDetails",
                column: "ProductQualityId");

            migrationBuilder.CreateIndex(
                name: "IX_BillTransactions_CustomerId",
                table: "BillTransactions",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_BillTransactions_Customers_CustomerId",
                table: "BillTransactions",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReturnOrderDetails_ReturnProductQualities_ProductQualityId",
                table: "ReturnOrderDetails",
                column: "ProductQualityId",
                principalTable: "ReturnProductQualities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BillTransactions_Customers_CustomerId",
                table: "BillTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_ReturnOrderDetails_ReturnProductQualities_ProductQualityId",
                table: "ReturnOrderDetails");

            migrationBuilder.DropTable(
                name: "ReturnProductQualities");

            migrationBuilder.DropIndex(
                name: "IX_ReturnOrderDetails_ProductQualityId",
                table: "ReturnOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_BillTransactions_CustomerId",
                table: "BillTransactions");

            migrationBuilder.DropColumn(
                name: "ProductQualityId",
                table: "ReturnOrderDetails");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "BillTransactions");

            migrationBuilder.DropColumn(
                name: "InvoiceNo",
                table: "BillTransactions");
        }
    }
}
