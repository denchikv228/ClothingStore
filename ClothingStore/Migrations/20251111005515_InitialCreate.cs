using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClothingStore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kategorii",
                columns: table => new
                {
                    KategoriaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazvanie = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategorii", x => x.KategoriaId);
                });

            migrationBuilder.CreateTable(
                name: "Polzovateli",
                columns: table => new
                {
                    PolzovatelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Imya = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pochta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gorod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ulitsa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kvartira = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Indeks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Polzovateli", x => x.PolzovatelId);
                });

            migrationBuilder.CreateTable(
                name: "Razmery",
                columns: table => new
                {
                    RazmerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Znachenie = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Razmery", x => x.RazmerId);
                });

            migrationBuilder.CreateTable(
                name: "Tovary",
                columns: table => new
                {
                    TovarId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazvanie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Opisanie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tsena = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Tsvet = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Foto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KategoriaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tovary", x => x.TovarId);
                    table.ForeignKey(
                        name: "FK_Tovary_Kategorii_KategoriaId",
                        column: x => x.KategoriaId,
                        principalTable: "Kategorii",
                        principalColumn: "KategoriaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Zakazy",
                columns: table => new
                {
                    ZakazId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataZakaza = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Stoimost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PolzovatelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zakazy", x => x.ZakazId);
                    table.ForeignKey(
                        name: "FK_Zakazy_Polzovateli_PolzovatelId",
                        column: x => x.PolzovatelId,
                        principalTable: "Polzovateli",
                        principalColumn: "PolzovatelId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Korzina",
                columns: table => new
                {
                    TovarId = table.Column<int>(type: "int", nullable: false),
                    PolzovatelId = table.Column<int>(type: "int", nullable: false),
                    Kolichestvo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Korzina", x => new { x.TovarId, x.PolzovatelId });
                    table.ForeignKey(
                        name: "FK_Korzina_Polzovateli_PolzovatelId",
                        column: x => x.PolzovatelId,
                        principalTable: "Polzovateli",
                        principalColumn: "PolzovatelId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Korzina_Tovary_TovarId",
                        column: x => x.TovarId,
                        principalTable: "Tovary",
                        principalColumn: "TovarId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RazmernyeRyady",
                columns: table => new
                {
                    RazmernyyRyadId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TovarId = table.Column<int>(type: "int", nullable: false),
                    RazmerId = table.Column<int>(type: "int", nullable: false),
                    KolichestvoNaSklade = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RazmernyeRyady", x => x.RazmernyyRyadId);
                    table.ForeignKey(
                        name: "FK_RazmernyeRyady_Razmery_RazmerId",
                        column: x => x.RazmerId,
                        principalTable: "Razmery",
                        principalColumn: "RazmerId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RazmernyeRyady_Tovary_TovarId",
                        column: x => x.TovarId,
                        principalTable: "Tovary",
                        principalColumn: "TovarId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PozitsiiZakaza",
                columns: table => new
                {
                    PozitsiyaZakazaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ZakazId = table.Column<int>(type: "int", nullable: false),
                    RazmernyyRyadId = table.Column<int>(type: "int", nullable: false),
                    Kolichestvo = table.Column<int>(type: "int", nullable: false),
                    TsenaNaMomentPokupki = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PozitsiiZakaza", x => x.PozitsiyaZakazaId);
                    table.ForeignKey(
                        name: "FK_PozitsiiZakaza_RazmernyeRyady_RazmernyyRyadId",
                        column: x => x.RazmernyyRyadId,
                        principalTable: "RazmernyeRyady",
                        principalColumn: "RazmernyyRyadId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PozitsiiZakaza_Zakazy_ZakazId",
                        column: x => x.ZakazId,
                        principalTable: "Zakazy",
                        principalColumn: "ZakazId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Korzina_PolzovatelId",
                table: "Korzina",
                column: "PolzovatelId");

            migrationBuilder.CreateIndex(
                name: "IX_PozitsiiZakaza_RazmernyyRyadId",
                table: "PozitsiiZakaza",
                column: "RazmernyyRyadId");

            migrationBuilder.CreateIndex(
                name: "IX_PozitsiiZakaza_ZakazId",
                table: "PozitsiiZakaza",
                column: "ZakazId");

            migrationBuilder.CreateIndex(
                name: "IX_RazmernyeRyady_RazmerId",
                table: "RazmernyeRyady",
                column: "RazmerId");

            migrationBuilder.CreateIndex(
                name: "IX_RazmernyeRyady_TovarId",
                table: "RazmernyeRyady",
                column: "TovarId");

            migrationBuilder.CreateIndex(
                name: "IX_Tovary_KategoriaId",
                table: "Tovary",
                column: "KategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Zakazy_PolzovatelId",
                table: "Zakazy",
                column: "PolzovatelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Korzina");

            migrationBuilder.DropTable(
                name: "PozitsiiZakaza");

            migrationBuilder.DropTable(
                name: "RazmernyeRyady");

            migrationBuilder.DropTable(
                name: "Zakazy");

            migrationBuilder.DropTable(
                name: "Razmery");

            migrationBuilder.DropTable(
                name: "Tovary");

            migrationBuilder.DropTable(
                name: "Polzovateli");

            migrationBuilder.DropTable(
                name: "Kategorii");
        }
    }
}
