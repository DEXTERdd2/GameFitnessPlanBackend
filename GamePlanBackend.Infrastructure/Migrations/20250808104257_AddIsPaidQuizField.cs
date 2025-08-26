using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GamePlanBackend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsPaidQuizField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPaidQuiz",
                table: "Tb_Quizzes",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPaidQuiz",
                table: "Tb_Quizzes");
        }
    }
}
