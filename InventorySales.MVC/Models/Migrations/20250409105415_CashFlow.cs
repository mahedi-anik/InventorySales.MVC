using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventorySales.MVC.Migrations
{
    /// <inheritdoc />
    public partial class CashFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Warehouses_WareHouseId",
                table: "PurchaseOrders");

            migrationBuilder.RenameColumn(
                name: "WareHouseId",
                table: "PurchaseOrders",
                newName: "WarehouseId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseOrders_WareHouseId",
                table: "PurchaseOrders",
                newName: "IX_PurchaseOrders_WarehouseId");

            migrationBuilder.AddColumn<int>(
                name: "CashFlowId",
                table: "SalesOrderDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CashFlowId",
                table: "ReturnOrderDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CashFlowId",
                table: "PurchaseOrderDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupplierPaymentId",
                table: "PurchaseOrderDetails",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CashFlowCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CashFlowCategoryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashFlowCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CashFlows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SalesOrderId = table.Column<int>(type: "int", nullable: true),
                    PurchaseOrderId = table.Column<int>(type: "int", nullable: true),
                    ReturnOrderId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashFlows", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SupplierPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentTypeId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PurchaseOrderId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplierPayments_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderDetails_CashFlowId",
                table: "SalesOrderDetails",
                column: "CashFlowId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnOrderDetails_CashFlowId",
                table: "ReturnOrderDetails",
                column: "CashFlowId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetails_CashFlowId",
                table: "PurchaseOrderDetails",
                column: "CashFlowId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetails_SupplierPaymentId",
                table: "PurchaseOrderDetails",
                column: "SupplierPaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayments_SupplierId",
                table: "SupplierPayments",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrderDetails_CashFlows_CashFlowId",
                table: "PurchaseOrderDetails",
                column: "CashFlowId",
                principalTable: "CashFlows",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrderDetails_SupplierPayments_SupplierPaymentId",
                table: "PurchaseOrderDetails",
                column: "SupplierPaymentId",
                principalTable: "SupplierPayments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Warehouses_WarehouseId",
                table: "PurchaseOrders",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReturnOrderDetails_CashFlows_CashFlowId",
                table: "ReturnOrderDetails",
                column: "CashFlowId",
                principalTable: "CashFlows",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesOrderDetails_CashFlows_CashFlowId",
                table: "SalesOrderDetails",
                column: "CashFlowId",
                principalTable: "CashFlows",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrderDetails_CashFlows_CashFlowId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrderDetails_SupplierPayments_SupplierPaymentId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Warehouses_WarehouseId",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_ReturnOrderDetails_CashFlows_CashFlowId",
                table: "ReturnOrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesOrderDetails_CashFlows_CashFlowId",
                table: "SalesOrderDetails");

            migrationBuilder.DropTable(
                name: "CashFlowCategories");

            migrationBuilder.DropTable(
                name: "CashFlows");

            migrationBuilder.DropTable(
                name: "SupplierPayments");

            migrationBuilder.DropIndex(
                name: "IX_SalesOrderDetails_CashFlowId",
                table: "SalesOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_ReturnOrderDetails_CashFlowId",
                table: "ReturnOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrderDetails_CashFlowId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrderDetails_SupplierPaymentId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropColumn(
                name: "CashFlowId",
                table: "SalesOrderDetails");

            migrationBuilder.DropColumn(
                name: "CashFlowId",
                table: "ReturnOrderDetails");

            migrationBuilder.DropColumn(
                name: "CashFlowId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropColumn(
                name: "SupplierPaymentId",
                table: "PurchaseOrderDetails");

            migrationBuilder.RenameColumn(
                name: "WarehouseId",
                table: "PurchaseOrders",
                newName: "WareHouseId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseOrders_WarehouseId",
                table: "PurchaseOrders",
                newName: "IX_PurchaseOrders_WareHouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Warehouses_WareHouseId",
                table: "PurchaseOrders",
                column: "WareHouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
