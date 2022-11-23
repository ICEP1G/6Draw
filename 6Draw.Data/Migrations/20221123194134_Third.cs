using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _6Draw.Data.Migrations
{
    public partial class Third : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SelectedNumberFive",
                table: "PlayedGrids");

            migrationBuilder.DropColumn(
                name: "SelectedNumberFour",
                table: "PlayedGrids");

            migrationBuilder.DropColumn(
                name: "SelectedNumberOne",
                table: "PlayedGrids");

            migrationBuilder.DropColumn(
                name: "SelectedNumberSix",
                table: "PlayedGrids");

            migrationBuilder.DropColumn(
                name: "SelectedNumberThree",
                table: "PlayedGrids");

            migrationBuilder.DropColumn(
                name: "SelectedNumberTwo",
                table: "PlayedGrids");

            migrationBuilder.DropColumn(
                name: "SelectedNumberFive",
                table: "Draws");

            migrationBuilder.DropColumn(
                name: "SelectedNumberFour",
                table: "Draws");

            migrationBuilder.DropColumn(
                name: "SelectedNumberOne",
                table: "Draws");

            migrationBuilder.DropColumn(
                name: "SelectedNumberSix",
                table: "Draws");

            migrationBuilder.DropColumn(
                name: "SelectedNumberThree",
                table: "Draws");

            migrationBuilder.DropColumn(
                name: "SelectedNumberTwo",
                table: "Draws");

            migrationBuilder.AddColumn<string>(
                name: "Numbers",
                table: "PlayedGrids",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Numbers",
                table: "Draws",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Numbers",
                table: "PlayedGrids");

            migrationBuilder.DropColumn(
                name: "Numbers",
                table: "Draws");

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberFive",
                table: "PlayedGrids",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberFour",
                table: "PlayedGrids",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberOne",
                table: "PlayedGrids",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberSix",
                table: "PlayedGrids",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberThree",
                table: "PlayedGrids",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberTwo",
                table: "PlayedGrids",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberFive",
                table: "Draws",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberFour",
                table: "Draws",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberOne",
                table: "Draws",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberSix",
                table: "Draws",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberThree",
                table: "Draws",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SelectedNumberTwo",
                table: "Draws",
                type: "int",
                nullable: true);
        }
    }
}
