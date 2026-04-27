using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tour.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "csapat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CsapatNev = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_csapat", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "versenyzo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nev = table.Column<string>(type: "TEXT", nullable: false),
                    CsapatId = table.Column<int>(type: "INTEGER", nullable: false),
                    Nemzetiseg = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_versenyzo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_versenyzo_csapat_CsapatId",
                        column: x => x.CsapatId,
                        principalTable: "csapat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "eredmeny",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VersenyzoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Szakasz = table.Column<int>(type: "INTEGER", nullable: false),
                    Ido = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eredmeny", x => x.Id);
                    table.ForeignKey(
                        name: "FK_eredmeny_versenyzo_VersenyzoId",
                        column: x => x.VersenyzoId,
                        principalTable: "versenyzo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_eredmeny_VersenyzoId",
                table: "eredmeny",
                column: "VersenyzoId");

            migrationBuilder.CreateIndex(
                name: "IX_versenyzo_CsapatId",
                table: "versenyzo",
                column: "CsapatId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "eredmeny");

            migrationBuilder.DropTable(
                name: "versenyzo");

            migrationBuilder.DropTable(
                name: "csapat");
        }
    }
}
