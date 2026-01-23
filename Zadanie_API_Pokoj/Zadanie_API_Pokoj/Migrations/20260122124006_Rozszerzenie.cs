using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zadanie_API_Pokoj.Migrations
{
    /// <inheritdoc />
    public partial class Rozszerzenie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Przedmioty",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nazwa = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Kategoria = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PokojId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Przedmioty", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Przedmioty_Pokoje_PokojId",
                        column: x => x.PokojId,
                        principalTable: "Pokoje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Dokumenty",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nazwa = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TypPliku = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PrzedmiotId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PokojId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dokumenty", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dokumenty_Pokoje_PokojId",
                        column: x => x.PokojId,
                        principalTable: "Pokoje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Dokumenty_Przedmioty_PrzedmiotId",
                        column: x => x.PrzedmiotId,
                        principalTable: "Przedmioty",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dokumenty_PokojId",
                table: "Dokumenty",
                column: "PokojId");

            migrationBuilder.CreateIndex(
                name: "IX_Dokumenty_PrzedmiotId",
                table: "Dokumenty",
                column: "PrzedmiotId");

            migrationBuilder.CreateIndex(
                name: "IX_Przedmioty_PokojId",
                table: "Przedmioty",
                column: "PokojId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Dokumenty");

            migrationBuilder.DropTable(
                name: "Przedmioty");
        }
    }
}
