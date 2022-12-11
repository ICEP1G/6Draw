using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _6Draw.Data.Migrations
{
    public partial class Four : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GainEarned",
                table: "PlayedGrids",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RightNumbers",
                table: "PlayedGrids",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GainEarned",
                table: "PlayedGrids");

            migrationBuilder.DropColumn(
                name: "RightNumbers",
                table: "PlayedGrids");
        }
    }
}
