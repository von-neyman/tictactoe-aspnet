using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicTacToe.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddUserLoginUniqueAndGameIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Users_Login",
                table: "Users",
                column: "Login",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Games_CreatorId",
                table: "Games",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Games_PlayerOId",
                table: "Games",
                column: "PlayerOId");

            migrationBuilder.CreateIndex(
                name: "IX_Games_PlayerXId",
                table: "Games",
                column: "PlayerXId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Login",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Games_CreatorId",
                table: "Games");

            migrationBuilder.DropIndex(
                name: "IX_Games_PlayerOId",
                table: "Games");

            migrationBuilder.DropIndex(
                name: "IX_Games_PlayerXId",
                table: "Games");
        }
    }
}
