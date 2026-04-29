using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecretHitlerGeekTime.Migrations
{
    /// <inheritdoc />
    public partial class lalka : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "games",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    is_liberal = table.Column<bool>(type: "bit", nullable: false),
                    date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    game_index = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_games", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "players",
                columns: table => new
                {
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    auto_increment_index = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    registration_date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_players", x => x.Name);
                });

            migrationBuilder.CreateTable(
                name: "aliances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    second_player_name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    role = table.Column<int>(type: "int", nullable: false),
                    is_won = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_aliances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_aliances_players_second_player_name",
                        column: x => x.second_player_name,
                        principalTable: "players",
                        principalColumn: "Name");
                });

            migrationBuilder.CreateTable(
                name: "archive",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    playerName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    year = table.Column<int>(type: "int", nullable: false),
                    month = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_archive", x => x.Id);
                    table.ForeignKey(
                        name: "FK_archive_players_playerName",
                        column: x => x.playerName,
                        principalTable: "players",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "best_player_count",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    playerName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    player_role = table.Column<int>(type: "int", nullable: false),
                    first_place_fascist_count = table.Column<int>(type: "int", nullable: false),
                    second_place_fascist_count = table.Column<int>(type: "int", nullable: false),
                    third_place_fascist_count = table.Column<int>(type: "int", nullable: false),
                    first_place_hitler_count = table.Column<int>(type: "int", nullable: false),
                    second_place_hitler_count = table.Column<int>(type: "int", nullable: false),
                    third_place_hitler_count = table.Column<int>(type: "int", nullable: false),
                    first_place_liberal_count = table.Column<int>(type: "int", nullable: false),
                    second_place_liberal_count = table.Column<int>(type: "int", nullable: false),
                    third_place_liberal_count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_best_player_count", x => x.Id);
                    table.ForeignKey(
                        name: "FK_best_player_count_players_playerName",
                        column: x => x.playerName,
                        principalTable: "players",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "playerStatistic",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    playerName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    role = table.Column<int>(type: "int", nullable: false),
                    role_winrate = table.Column<int>(type: "int", nullable: false),
                    role_played_games = table.Column<int>(type: "int", nullable: false),
                    role_won_games = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_playerStatistic", x => x.Id);
                    table.ForeignKey(
                        name: "FK_playerStatistic_players_playerName",
                        column: x => x.playerName,
                        principalTable: "players",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "playerGames",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GameId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlayerName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    role = table.Column<int>(type: "int", nullable: false),
                    is_won = table.Column<bool>(type: "bit", nullable: false),
                    aliance_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_playerGames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_playerGames_aliances_aliance_id",
                        column: x => x.aliance_id,
                        principalTable: "aliances",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_playerGames_games_GameId",
                        column: x => x.GameId,
                        principalTable: "games",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_playerGames_players_PlayerName",
                        column: x => x.PlayerName,
                        principalTable: "players",
                        principalColumn: "Name",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "player_month_statistics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    player_monthId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    role = table.Column<int>(type: "int", nullable: false),
                    role_winrate = table.Column<int>(type: "int", nullable: false),
                    role_played_games = table.Column<int>(type: "int", nullable: false),
                    role_won_games = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_player_month_statistics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_player_month_statistics_archive_player_monthId",
                        column: x => x.player_monthId,
                        principalTable: "archive",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_aliances_second_player_name",
                table: "aliances",
                column: "second_player_name");

            migrationBuilder.CreateIndex(
                name: "IX_archive_playerName",
                table: "archive",
                column: "playerName");

            migrationBuilder.CreateIndex(
                name: "IX_best_player_count_playerName",
                table: "best_player_count",
                column: "playerName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_player_month_statistics_player_monthId",
                table: "player_month_statistics",
                column: "player_monthId");

            migrationBuilder.CreateIndex(
                name: "IX_playerGames_aliance_id",
                table: "playerGames",
                column: "aliance_id",
                unique: true,
                filter: "[aliance_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_playerGames_GameId",
                table: "playerGames",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_playerGames_PlayerName",
                table: "playerGames",
                column: "PlayerName");

            migrationBuilder.CreateIndex(
                name: "player_auto_increment_index",
                table: "players",
                column: "auto_increment_index");

            migrationBuilder.CreateIndex(
                name: "IX_playerStatistic_playerName",
                table: "playerStatistic",
                column: "playerName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "best_player_count");

            migrationBuilder.DropTable(
                name: "player_month_statistics");

            migrationBuilder.DropTable(
                name: "playerGames");

            migrationBuilder.DropTable(
                name: "playerStatistic");

            migrationBuilder.DropTable(
                name: "archive");

            migrationBuilder.DropTable(
                name: "aliances");

            migrationBuilder.DropTable(
                name: "games");

            migrationBuilder.DropTable(
                name: "players");
        }
    }
}
