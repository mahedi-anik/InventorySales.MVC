using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventorySales.MVC.Migrations
{
    /// <inheritdoc />
    public partial class CashFlowId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CashFlowId",
                table: "SupplierPayments",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CashFlowId",
                table: "SupplierPayments");
        }
    }
}
