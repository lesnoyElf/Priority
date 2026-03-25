using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PriorityIntegration.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IntegrationLogs_Orders_OrderId",
                table: "IntegrationLogs");

            migrationBuilder.AlterColumn<int>(
                name: "OrderId",
                table: "IntegrationLogs",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_IntegrationLogs_Orders_OrderId",
                table: "IntegrationLogs",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IntegrationLogs_Orders_OrderId",
                table: "IntegrationLogs");

            migrationBuilder.AlterColumn<int>(
                name: "OrderId",
                table: "IntegrationLogs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_IntegrationLogs_Orders_OrderId",
                table: "IntegrationLogs",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
