using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VerificaEfCore.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Campionati",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    DataInizio = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Paese = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Campionati", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Partite",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataPartita = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    CampionatoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Stadio = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Partite", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Partite_Campionati_CampionatoId",
                        column: x => x.CampionatoId,
                        principalTable: "Campionati",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Calciatori",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Cognome = table.Column<string>(type: "TEXT", nullable: false),
                    Nazionalità = table.Column<string>(type: "TEXT", nullable: false),
                    PartitaId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calciatori", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Calciatori_Partite_PartitaId",
                        column: x => x.PartitaId,
                        principalTable: "Partite",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Gioca",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CampionatoId = table.Column<int>(type: "INTEGER", nullable: false),
                    CalciatoreId = table.Column<int>(type: "INTEGER", nullable: false),
                    GoalSegnati = table.Column<int>(type: "INTEGER", nullable: false),
                    PartiteGiocate = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gioca", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gioca_Calciatori_CalciatoreId",
                        column: x => x.CalciatoreId,
                        principalTable: "Calciatori",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Gioca_Campionati_CampionatoId",
                        column: x => x.CampionatoId,
                        principalTable: "Campionati",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Calciatori_PartitaId",
                table: "Calciatori",
                column: "PartitaId");

            migrationBuilder.CreateIndex(
                name: "IX_Gioca_CalciatoreId",
                table: "Gioca",
                column: "CalciatoreId");

            migrationBuilder.CreateIndex(
                name: "IX_Gioca_CampionatoId",
                table: "Gioca",
                column: "CampionatoId");

            migrationBuilder.CreateIndex(
                name: "IX_Partite_CampionatoId",
                table: "Partite",
                column: "CampionatoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Gioca");

            migrationBuilder.DropTable(
                name: "Calciatori");

            migrationBuilder.DropTable(
                name: "Partite");

            migrationBuilder.DropTable(
                name: "Campionati");
        }
    }
}
