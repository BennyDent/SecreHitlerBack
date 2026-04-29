using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecretHitlerGeekTime.Migrations
{
    /// <inheritdoc />
    public partial class lalka15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "player_auto_increment_index",
                table: "players");

            migrationBuilder.DropColumn(
                name: "auto_increment_index",
                table: "players");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "auto_increment_index",
                table: "players",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.CreateIndex(
                name: "player_auto_increment_index",
                table: "players",
                column: "auto_increment_index");
        }
    }
}
