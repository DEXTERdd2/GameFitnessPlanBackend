using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GamePlanBackend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddResultDataToTbQuiz : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResultData",
                table: "Tb_Quizzes",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResultData",
                table: "Tb_Quizzes");
        }
    }
}
