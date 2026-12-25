using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtoParcaB2B.Migrations
{
    /// <inheritdoc />
    public partial class ProfesyonelSurum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DigerOemNolar",
                table: "Urunler",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "KategoriId",
                table: "Urunler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "KdvOrani",
                table: "Urunler",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "KritikStok",
                table: "Urunler",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RafNo",
                table: "Urunler",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "AraToplam",
                table: "Siparisler",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "KargoFirmasi",
                table: "Siparisler",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "KargoTakipNo",
                table: "Siparisler",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Kaydeden",
                table: "Siparisler",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "KdvTutari",
                table: "Siparisler",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Notlar",
                table: "Siparisler",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "IadeAdedi",
                table: "SiparisKalemleri",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "KdvOrani",
                table: "SiparisKalemleri",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "KdvTutari",
                table: "SiparisKalemleri",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Adres",
                table: "Bayiler",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "RiskLimiti",
                table: "Bayiler",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "VergiDairesi",
                table: "Bayiler",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VergiNo",
                table: "Bayiler",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: false,
                defaultValue: "");

            // Eski kayıtlar için başlangıç değerleri
            migrationBuilder.Sql("UPDATE Urunler SET KdvOrani = 20, KritikStok = 10");
            migrationBuilder.Sql("UPDATE Siparisler SET AraToplam = ToplamTutar");
            migrationBuilder.Sql("UPDATE Bayiler SET RiskLimiti = 100000");

            migrationBuilder.CreateTable(
                name: "FirmaAyarlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirmaAdi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    VergiDairesi = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    VergiNo = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    VarsayilanRiskLimiti = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    VarsayilanKdvOrani = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FirmaAyarlari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IslemKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Konu = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IslemKayitlari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kategoriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SifreOzeti = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Rol = table.Column<int>(type: "int", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    SonGiris = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HataliGiris = table.Column<int>(type: "int", nullable: false),
                    KilitBitis = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_KategoriId",
                table: "Urunler",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_OemNo",
                table: "Urunler",
                column: "OemNo");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_UrunKodu",
                table: "Urunler",
                column: "UrunKodu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IslemKayitlari_Tarih",
                table: "IslemKayitlari",
                column: "Tarih");

            migrationBuilder.CreateIndex(
                name: "IX_Kategoriler_Ad",
                table: "Kategoriler",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_KullaniciAdi",
                table: "Kullanicilar",
                column: "KullaniciAdi",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Urunler_Kategoriler_KategoriId",
                table: "Urunler",
                column: "KategoriId",
                principalTable: "Kategoriler",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Urunler_Kategoriler_KategoriId",
                table: "Urunler");

            migrationBuilder.DropTable(
                name: "FirmaAyarlari");

            migrationBuilder.DropTable(
                name: "IslemKayitlari");

            migrationBuilder.DropTable(
                name: "Kategoriler");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropIndex(
                name: "IX_Urunler_KategoriId",
                table: "Urunler");

            migrationBuilder.DropIndex(
                name: "IX_Urunler_OemNo",
                table: "Urunler");

            migrationBuilder.DropIndex(
                name: "IX_Urunler_UrunKodu",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "DigerOemNolar",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "KategoriId",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "KdvOrani",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "KritikStok",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "RafNo",
                table: "Urunler");

            migrationBuilder.DropColumn(
                name: "AraToplam",
                table: "Siparisler");

            migrationBuilder.DropColumn(
                name: "KargoFirmasi",
                table: "Siparisler");

            migrationBuilder.DropColumn(
                name: "KargoTakipNo",
                table: "Siparisler");

            migrationBuilder.DropColumn(
                name: "Kaydeden",
                table: "Siparisler");

            migrationBuilder.DropColumn(
                name: "KdvTutari",
                table: "Siparisler");

            migrationBuilder.DropColumn(
                name: "Notlar",
                table: "Siparisler");

            migrationBuilder.DropColumn(
                name: "IadeAdedi",
                table: "SiparisKalemleri");

            migrationBuilder.DropColumn(
                name: "KdvOrani",
                table: "SiparisKalemleri");

            migrationBuilder.DropColumn(
                name: "KdvTutari",
                table: "SiparisKalemleri");

            migrationBuilder.DropColumn(
                name: "Adres",
                table: "Bayiler");

            migrationBuilder.DropColumn(
                name: "RiskLimiti",
                table: "Bayiler");

            migrationBuilder.DropColumn(
                name: "VergiDairesi",
                table: "Bayiler");

            migrationBuilder.DropColumn(
                name: "VergiNo",
                table: "Bayiler");
        }
    }
}
