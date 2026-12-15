using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Othello.Migrations
{
    /// <inheritdoc />
    public partial class init_pt_3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "GamePlayer",
                newName: "UserIdId");

            migrationBuilder.RenameColumn(
                name: "GameId",
                table: "GamePlayer",
                newName: "GameIdId");

            migrationBuilder.AlterColumn<string>(
                name: "BoardState",
                table: "Gameboard",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateIndex(
                name: "IX_GamePlayer_GameIdId",
                table: "GamePlayer",
                column: "GameIdId");

            migrationBuilder.CreateIndex(
                name: "IX_GamePlayer_UserIdId",
                table: "GamePlayer",
                column: "UserIdId");

            migrationBuilder.AddForeignKey(
                name: "FK_GamePlayer_Game_GameIdId",
                table: "GamePlayer",
                column: "GameIdId",
                principalTable: "Game",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GamePlayer_User_UserIdId",
                table: "GamePlayer",
                column: "UserIdId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GamePlayer_Game_GameIdId",
                table: "GamePlayer");

            migrationBuilder.DropForeignKey(
                name: "FK_GamePlayer_User_UserIdId",
                table: "GamePlayer");

            migrationBuilder.DropIndex(
                name: "IX_GamePlayer_GameIdId",
                table: "GamePlayer");

            migrationBuilder.DropIndex(
                name: "IX_GamePlayer_UserIdId",
                table: "GamePlayer");

            migrationBuilder.RenameColumn(
                name: "UserIdId",
                table: "GamePlayer",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "GameIdId",
                table: "GamePlayer",
                newName: "GameId");

            migrationBuilder.AlterColumn<string>(
                name: "BoardState",
                table: "Gameboard",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }
    }
}
