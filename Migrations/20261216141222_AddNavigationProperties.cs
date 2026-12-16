using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Othello.Migrations
{
    /// <inheritdoc />
    public partial class AddNavigationProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GamePlayer_Game_GameIdId",
                table: "GamePlayer");

            migrationBuilder.DropForeignKey(
                name: "FK_GamePlayer_User_UserIdId",
                table: "GamePlayer");

            migrationBuilder.RenameColumn(
                name: "UserIdId",
                table: "GamePlayer",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "GameIdId",
                table: "GamePlayer",
                newName: "GameId");

            migrationBuilder.RenameIndex(
                name: "IX_GamePlayer_UserIdId",
                table: "GamePlayer",
                newName: "IX_GamePlayer_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_GamePlayer_GameIdId",
                table: "GamePlayer",
                newName: "IX_GamePlayer_GameId");

            migrationBuilder.CreateIndex(
                name: "IX_Move_GamePlayerId",
                table: "Move",
                column: "GamePlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_Gameboard_GameId",
                table: "Gameboard",
                column: "GameId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Gameboard_Game_GameId",
                table: "Gameboard",
                column: "GameId",
                principalTable: "Game",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GamePlayer_Game_GameId",
                table: "GamePlayer",
                column: "GameId",
                principalTable: "Game",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GamePlayer_User_UserId",
                table: "GamePlayer",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Move_GamePlayer_GamePlayerId",
                table: "Move",
                column: "GamePlayerId",
                principalTable: "GamePlayer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gameboard_Game_GameId",
                table: "Gameboard");

            migrationBuilder.DropForeignKey(
                name: "FK_GamePlayer_Game_GameId",
                table: "GamePlayer");

            migrationBuilder.DropForeignKey(
                name: "FK_GamePlayer_User_UserId",
                table: "GamePlayer");

            migrationBuilder.DropForeignKey(
                name: "FK_Move_GamePlayer_GamePlayerId",
                table: "Move");

            migrationBuilder.DropIndex(
                name: "IX_Move_GamePlayerId",
                table: "Move");

            migrationBuilder.DropIndex(
                name: "IX_Gameboard_GameId",
                table: "Gameboard");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "GamePlayer",
                newName: "UserIdId");

            migrationBuilder.RenameColumn(
                name: "GameId",
                table: "GamePlayer",
                newName: "GameIdId");

            migrationBuilder.RenameIndex(
                name: "IX_GamePlayer_UserId",
                table: "GamePlayer",
                newName: "IX_GamePlayer_UserIdId");

            migrationBuilder.RenameIndex(
                name: "IX_GamePlayer_GameId",
                table: "GamePlayer",
                newName: "IX_GamePlayer_GameIdId");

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
    }
}
