using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtoParcaB2B.Migrations
{
    /// <inheritdoc />
    public partial class AddIskontoVeKampanya : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IskontoGrubuId",
                table: "Bayiler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "IskontoGruplari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IskontoOrani = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IskontoGruplari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kampanyalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IndirimOrani = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kampanyalar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KampanyaUrunler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KampanyaId = table.Column<int>(type: "int", nullable: false),
                    UrunId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KampanyaUrunler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KampanyaUrunler_Kampanyalar_KampanyaId",
                        column: x => x.KampanyaId,
                        principalTable: "Kampanyalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KampanyaUrunler_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bayiler_IskontoGrubuId",
                table: "Bayiler",
                column: "IskontoGrubuId");

            migrationBuilder.CreateIndex(
                name: "IX_IskontoGruplari_Ad",
                table: "IskontoGruplari",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KampanyaUrunler_KampanyaId_UrunId",
                table: "KampanyaUrunler",
                columns: new[] { "KampanyaId", "UrunId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KampanyaUrunler_UrunId",
                table: "KampanyaUrunler",
                column: "UrunId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bayiler_IskontoGruplari_IskontoGrubuId",
                table: "Bayiler",
                column: "IskontoGrubuId",
                principalTable: "IskontoGruplari",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bayiler_IskontoGruplari_IskontoGrubuId",
                table: "Bayiler");

            migrationBuilder.DropTable(
                name: "IskontoGruplari");

            migrationBuilder.DropTable(
                name: "KampanyaUrunler");

            migrationBuilder.DropTable(
                name: "Kampanyalar");

            migrationBuilder.DropIndex(
                name: "IX_Bayiler_IskontoGrubuId",
                table: "Bayiler");

            migrationBuilder.DropColumn(
                name: "IskontoGrubuId",
                table: "Bayiler");
        }
    }
}
