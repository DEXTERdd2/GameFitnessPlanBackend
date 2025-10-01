using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GamePlanBackend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Create_Tb_QuizCooldown : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tb_QuizCooldowns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    QuizPk = table.Column<int>(type: "int", nullable: false),
                    LastPlayedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NextPlayableAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tb_QuizCooldowns", x => x.Id);

                    // keep cascade from Quiz -> Cooldowns
                    table.ForeignKey(
                        name: "FK_Tb_QuizCooldowns_Tb_Quizzes_QuizPk",
                        column: x => x.QuizPk,
                        principalTable: "Tb_Quizzes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);

                    // change User -> Cooldowns to NO ACTION (i.e., no cascade)
                    table.ForeignKey(
                        name: "FK_Tb_QuizCooldowns_Tb_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Tb_Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tb_QuizCooldowns_QuizPk",
                table: "Tb_QuizCooldowns",
                column: "QuizPk");

            migrationBuilder.CreateIndex(
                name: "IX_Tb_QuizCooldowns_UserId",
                table: "Tb_QuizCooldowns",
                column: "UserId");

            // ensure a user can have only one cooldown per quiz
            migrationBuilder.CreateIndex(
                name: "IX_Tb_QuizCooldowns_User_Quiz_Unique",
                table: "Tb_QuizCooldowns",
                columns: new[] { "UserId", "QuizPk" },
                unique: true);
        }

    }

}
