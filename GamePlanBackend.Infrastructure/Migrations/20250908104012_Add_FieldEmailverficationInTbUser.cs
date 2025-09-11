using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GamePlanBackend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_FieldEmailverficationInTbUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EmailVerificationExpiry",
                table: "Tb_Users",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailVerificationToken",
                table: "Tb_Users",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "IsEmailVerified",
                table: "Tb_Users",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailVerificationExpiry",
                table: "Tb_Users");

            migrationBuilder.DropColumn(
                name: "EmailVerificationToken",
                table: "Tb_Users");

            migrationBuilder.DropColumn(
                name: "IsEmailVerified",
                table: "Tb_Users");
        }
    }
}
