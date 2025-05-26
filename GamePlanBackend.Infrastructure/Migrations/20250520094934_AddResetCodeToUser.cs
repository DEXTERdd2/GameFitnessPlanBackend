using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GamePlanBackend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddResetCodeToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResetCode",
                table: "Tb_Users",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "ResetCodeExpiry",
                table: "Tb_Users",
                type: "datetime(6)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResetCode",
                table: "Tb_Users");

            migrationBuilder.DropColumn(
                name: "ResetCodeExpiry",
                table: "Tb_Users");
        }
    }
}
