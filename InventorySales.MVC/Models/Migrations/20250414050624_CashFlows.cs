using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventorySales.MVC.Migrations
{
    /// <inheritdoc />
    public partial class CashFlows : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Type",
                table: "CashFlows",
                newName: "CashFlowCategoryId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "TransactionDate",
                table: "CashFlows",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "PaymentTypeId",
                table: "CashFlows",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierPayments_PaymentTypeId",
                table: "SupplierPayments",
                column: "PaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CashFlows_CashFlowCategoryId",
                table: "CashFlows",
                column: "CashFlowCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CashFlows_PaymentTypeId",
                table: "CashFlows",
                column: "PaymentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CashFlows_CashFlowCategories_CashFlowCategoryId",
                table: "CashFlows",
                column: "CashFlowCategoryId",
                principalTable: "CashFlowCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CashFlows_PaymentTypes_PaymentTypeId",
                table: "CashFlows",
                column: "PaymentTypeId",
                principalTable: "PaymentTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierPayments_PaymentTypes_PaymentTypeId",
                table: "SupplierPayments",
                column: "PaymentTypeId",
                principalTable: "PaymentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CashFlows_CashFlowCategories_CashFlowCategoryId",
                table: "CashFlows");

            migrationBuilder.DropForeignKey(
                name: "FK_CashFlows_PaymentTypes_PaymentTypeId",
                table: "CashFlows");

            migrationBuilder.DropForeignKey(
                name: "FK_SupplierPayments_PaymentTypes_PaymentTypeId",
                table: "SupplierPayments");

            migrationBuilder.DropIndex(
                name: "IX_SupplierPayments_PaymentTypeId",
                table: "SupplierPayments");

            migrationBuilder.DropIndex(
                name: "IX_CashFlows_CashFlowCategoryId",
                table: "CashFlows");

            migrationBuilder.DropIndex(
                name: "IX_CashFlows_PaymentTypeId",
                table: "CashFlows");

            migrationBuilder.DropColumn(
                name: "PaymentTypeId",
                table: "CashFlows");

            migrationBuilder.RenameColumn(
                name: "CashFlowCategoryId",
                table: "CashFlows",
                newName: "Type");

            migrationBuilder.AlterColumn<DateTime>(
                name: "TransactionDate",
                table: "CashFlows",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }
    }
}
