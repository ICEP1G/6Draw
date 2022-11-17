using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _6Draw.Data.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Draws",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SelectedNumberOne = table.Column<int>(type: "int", nullable: true),
                    SelectedNumberTwo = table.Column<int>(type: "int", nullable: true),
                    SelectedNumberThree = table.Column<int>(type: "int", nullable: true),
                    SelectedNumberFour = table.Column<int>(type: "int", nullable: true),
                    SelectedNumberFive = table.Column<int>(type: "int", nullable: true),
                    SelectedNumberSix = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Draws", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayedGrids",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SelectedNumberOne = table.Column<int>(type: "int", nullable: true),
                    SelectedNumberTwo = table.Column<int>(type: "int", nullable: true),
                    SelectedNumberThree = table.Column<int>(type: "int", nullable: true),
                    SelectedNumberFour = table.Column<int>(type: "int", nullable: true),
                    SelectedNumberFive = table.Column<int>(type: "int", nullable: true),
                    SelectedNumberSix = table.Column<int>(type: "int", nullable: true),
                    AccessCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DrawId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayedGrids", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayedGrids_Draws_DrawId",
                        column: x => x.DrawId,
                        principalTable: "Draws",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlayedGrids_DrawId",
                table: "PlayedGrids",
                column: "DrawId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlayedGrids");

            migrationBuilder.DropTable(
                name: "Draws");
        }
    }
}
