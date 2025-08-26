using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GamePlanBackend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddItemCategoryAndItemRarityToLootbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rarity",
                table: "Tb_Lootboxes");

            migrationBuilder.AddColumn<int>(
                name: "ItemCategory",
                table: "Tb_Lootboxes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ItemRarity",
                table: "Tb_Lootboxes",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemCategory",
                table: "Tb_Lootboxes");

            migrationBuilder.DropColumn(
                name: "ItemRarity",
                table: "Tb_Lootboxes");

            migrationBuilder.AddColumn<string>(
                name: "Rarity",
                table: "Tb_Lootboxes",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
