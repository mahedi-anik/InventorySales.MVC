using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventorySales.MVC.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCashFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrderDetails_CashFlows_CashFlowId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrderDetails_SupplierPayments_SupplierPaymentId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrderDetails_CashFlowId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrderDetails_SupplierPaymentId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropColumn(
                name: "CashFlowId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropColumn(
                name: "SupplierPaymentId",
                table: "PurchaseOrderDetails");

            migrationBuilder.AddColumn<int>(
                name: "CashFlowId",
                table: "PurchaseOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupplierPaymentId",
                table: "PurchaseOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "CashFlows",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_CashFlowId",
                table: "PurchaseOrders",
                column: "CashFlowId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_SupplierPaymentId",
                table: "PurchaseOrders",
                column: "SupplierPaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_CashFlows_SupplierId",
                table: "CashFlows",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_CashFlows_Suppliers_SupplierId",
                table: "CashFlows",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_CashFlows_CashFlowId",
                table: "PurchaseOrders",
                column: "CashFlowId",
                principalTable: "CashFlows",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_SupplierPayments_SupplierPaymentId",
                table: "PurchaseOrders",
                column: "SupplierPaymentId",
                principalTable: "SupplierPayments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CashFlows_Suppliers_SupplierId",
                table: "CashFlows");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_CashFlows_CashFlowId",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_SupplierPayments_SupplierPaymentId",
                table: "PurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_CashFlowId",
                table: "PurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_SupplierPaymentId",
                table: "PurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_CashFlows_SupplierId",
                table: "CashFlows");

            migrationBuilder.DropColumn(
                name: "CashFlowId",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "SupplierPaymentId",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "CashFlows");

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

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetails_CashFlowId",
                table: "PurchaseOrderDetails",
                column: "CashFlowId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetails_SupplierPaymentId",
                table: "PurchaseOrderDetails",
                column: "SupplierPaymentId");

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
        }
    }
}
