using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtoParcaB2B.Migrations
{
    /// <inheritdoc />
    public partial class AddAracUyumlulugu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MuadilGrupKodu",
                table: "Urunler",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OemNo",
                table: "Urunler",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "AracMarkalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AracMarkalari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AracModelleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AracMarkaId = table.Column<int>(type: "int", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AracModelleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AracModelleri_AracMarkalari_AracMarkaId",
                        column: x => x.AracMarkaId,
                        principalTable: "AracMarkalari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UrunAraclar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    AracModelId = table.Column<int>(type: "int", nullable: false),
                    BaslangicYili = table.Column<int>(type: "int", nullable: false),
                    BitisYili = table.Column<int>(type: "int", nullable: false),
                    MotorBilgisi = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UrunAraclar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UrunAraclar_AracModelleri_AracModelId",
                        column: x => x.AracModelId,
                        principalTable: "AracModelleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UrunAraclar_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AracMarkalari_Ad",
                table: "AracMarkalari",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AracModelleri_AracMarkaId_Ad",
                table: "AracModelleri",
                columns: new[] { "AracMarkaId", "Ad" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UrunAraclar_AracModelId",
                table: "UrunAraclar",
                column: "AracModelId");

            migrationBuilder.CreateIndex(
                name: "IX_UrunAraclar_UrunId_AracModelId_BaslangicYili_BitisYili_MotorBilgisi",
                table: "UrunAraclar",
                columns: new[] { "UrunId", "AracModelId", "BaslangicYili", "BitisYili", "MotorBilgisi" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UrunAraclar");

            migrationBuilder.DropTable(
                name: "AracModelleri");

            migrationBuilder.DropTable(
                name: "AracMarkalari");

            migrationBuilder.DropColumn(
                name: "MuadilGrupKodu",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "OemNo",
                table: "Urunler");
        }
    }
}
