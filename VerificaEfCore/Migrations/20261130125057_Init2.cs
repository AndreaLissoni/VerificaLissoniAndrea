using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VerificaEfCore.Migrations
{
    /// <inheritdoc />
    public partial class Init2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Arbitri",
                columns: table => new
                {
                    ArbitroId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Cognome = table.Column<string>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Età = table.Column<int>(type: "INTEGER", nullable: false),
                    Città = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Arbitri", x => x.ArbitroId);
                });

            migrationBuilder.CreateTable(
                name: "Designazioni",
                columns: table => new
                {
                    ArbitroId = table.Column<int>(type: "INTEGER", nullable: false),
                    PartitaId = table.Column<int>(type: "INTEGER", nullable: false),
                    DataDiAssegnazione = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Tariffa = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Designazioni", x => new { x.ArbitroId, x.PartitaId });
                    table.ForeignKey(
                        name: "FK_Designazioni_Arbitri_ArbitroId",
                        column: x => x.ArbitroId,
                        principalTable: "Arbitri",
                        principalColumn: "ArbitroId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Designazioni_Partite_PartitaId",
                        column: x => x.PartitaId,
                        principalTable: "Partite",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Designazioni_PartitaId",
                table: "Designazioni",
                column: "PartitaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Designazioni");

            migrationBuilder.DropTable(
                name: "Arbitri");
        }
    }
}
