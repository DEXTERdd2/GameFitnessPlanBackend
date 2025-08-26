using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GamePlanBackend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentReferenceToLootboxOpenLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentRef",
                table: "Tb_LootboxOpenLogs");

            migrationBuilder.AddColumn<int>(
                name: "PaymentId",
                table: "Tb_LootboxOpenLogs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tb_LootboxOpenLogs_PaymentId",
                table: "Tb_LootboxOpenLogs",
                column: "PaymentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tb_LootboxOpenLogs_Tb_Payments_PaymentId",
                table: "Tb_LootboxOpenLogs",
                column: "PaymentId",
                principalTable: "Tb_Payments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tb_LootboxOpenLogs_Tb_Payments_PaymentId",
                table: "Tb_LootboxOpenLogs");

            migrationBuilder.DropIndex(
                name: "IX_Tb_LootboxOpenLogs_PaymentId",
                table: "Tb_LootboxOpenLogs");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                table: "Tb_LootboxOpenLogs");

            migrationBuilder.AddColumn<string>(
                name: "PaymentRef",
                table: "Tb_LootboxOpenLogs",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
