using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lab9EgzaminKomisyjny.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WnioskiEgzaminKomisyjny",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Miejscowosc = table.Column<string>(type: "TEXT", nullable: false),
                    DataZlozenia = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Imie = table.Column<string>(type: "TEXT", nullable: false),
                    Nazwisko = table.Column<string>(type: "TEXT", nullable: false),
                    NumerAlbumu = table.Column<string>(type: "TEXT", nullable: false),
                    KierunekStudiow = table.Column<string>(type: "TEXT", nullable: false),
                    StopienStudiow = table.Column<string>(type: "TEXT", nullable: false),
                    FormaStudiow = table.Column<string>(type: "TEXT", nullable: false),
                    Semestr = table.Column<string>(type: "TEXT", nullable: false),
                    RokAkademicki = table.Column<string>(type: "TEXT", nullable: false),
                    NazwaPrzedmiotu = table.Column<string>(type: "TEXT", nullable: false),
                    Prowadzacy = table.Column<string>(type: "TEXT", nullable: false),
                    DataEgzaminu = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Uzasadnienie = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WnioskiEgzaminKomisyjny", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WnioskiEgzaminKomisyjny");
        }
    }
}
