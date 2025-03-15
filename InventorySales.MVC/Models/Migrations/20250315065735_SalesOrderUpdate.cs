using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventorySales.MVC.Migrations
{
    /// <inheritdoc />
    public partial class SalesOrderUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "SalesOrderDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WareHouseId",
                table: "SalesOrderDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderDetails_SupplierId",
                table: "SalesOrderDetails",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderDetails_WareHouseId",
                table: "SalesOrderDetails",
                column: "WareHouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesOrderDetails_Suppliers_SupplierId",
                table: "SalesOrderDetails",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesOrderDetails_Warehouses_WareHouseId",
                table: "SalesOrderDetails",
                column: "WareHouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalesOrderDetails_Suppliers_SupplierId",
                table: "SalesOrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesOrderDetails_Warehouses_WareHouseId",
                table: "SalesOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_SalesOrderDetails_SupplierId",
                table: "SalesOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_SalesOrderDetails_WareHouseId",
                table: "SalesOrderDetails");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "SalesOrderDetails");

            migrationBuilder.DropColumn(
                name: "WareHouseId",
                table: "SalesOrderDetails");
        }
    }
}
