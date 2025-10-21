using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace elektrijaam.Migrations
{
    /// <inheritdoc />
    public partial class AddElektrijaamModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Asukohad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tanav = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Maja = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Linn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Postiindeks = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Asukohad", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kontaktandmed",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kontaktandmed", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Maksestaatused",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Makseseisund = table.Column<bool>(type: "bit", nullable: false),
                    MaksmiseTahtaeg = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MakstudSumma = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaksmiseKuupaev = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Maksestaatused", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Seadmed",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nimetus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tootja = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JargmineHooldusaeg = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Jaakmaksumus = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Soetusmaksumus = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Aktiivne = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seadmed", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tarbijad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nimi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KontaktandmedId = table.Column<int>(type: "int", nullable: false),
                    AsukohtId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tarbijad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tarbijad_Asukohad_AsukohtId",
                        column: x => x.AsukohtId,
                        principalTable: "Asukohad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tarbijad_Kontaktandmed_KontaktandmedId",
                        column: x => x.KontaktandmedId,
                        principalTable: "Kontaktandmed",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Arved",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kuupaev = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TarbimiseKogus = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Summa = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaksestaatusId = table.Column<int>(type: "int", nullable: false),
                    TarbijaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Arved", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Arved_Maksestaatused_MaksestaatusId",
                        column: x => x.MaksestaatusId,
                        principalTable: "Maksestaatused",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Arved_Tarbijad_TarbijaId",
                        column: x => x.TarbijaId,
                        principalTable: "Tarbijad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Arved_MaksestaatusId",
                table: "Arved",
                column: "MaksestaatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Arved_TarbijaId",
                table: "Arved",
                column: "TarbijaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarbijad_AsukohtId",
                table: "Tarbijad",
                column: "AsukohtId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarbijad_KontaktandmedId",
                table: "Tarbijad",
                column: "KontaktandmedId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Arved");

            migrationBuilder.DropTable(
                name: "Seadmed");

            migrationBuilder.DropTable(
                name: "Maksestaatused");

            migrationBuilder.DropTable(
                name: "Tarbijad");

            migrationBuilder.DropTable(
                name: "Asukohad");

            migrationBuilder.DropTable(
                name: "Kontaktandmed");
        }
    }
}
