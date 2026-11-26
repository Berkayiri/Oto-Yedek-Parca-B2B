using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OtoParcaB2B.Migrations
{
    /// <inheritdoc />
    public partial class BayiAlanlariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FirmaAdi",
                table: "Bayiler",
                newName: "Unvan");

            migrationBuilder.AddColumn<bool>(
                name: "Aktif",
                table: "Bayiler",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "BayiKodu",
                table: "Bayiler",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Eposta",
                table: "Bayiler",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "IskontoOrani",
                table: "Bayiler",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "YetkiliKisi",
                table: "Bayiler",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("UPDATE [Bayiler] SET [BayiKodu] = CONCAT(N'BAY-', [Id]), [Aktif] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Bayiler_BayiKodu",
                table: "Bayiler",
                column: "BayiKodu",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bayiler_BayiKodu",
                table: "Bayiler");

            migrationBuilder.DropColumn(
                name: "Aktif",
                table: "Bayiler");

            migrationBuilder.DropColumn(
                name: "BayiKodu",
                table: "Bayiler");

            migrationBuilder.DropColumn(
                name: "Eposta",
                table: "Bayiler");

            migrationBuilder.DropColumn(
                name: "IskontoOrani",
                table: "Bayiler");

            migrationBuilder.DropColumn(
                name: "YetkiliKisi",
                table: "Bayiler");

            migrationBuilder.RenameColumn(
                name: "Unvan",
                table: "Bayiler",
                newName: "FirmaAdi");
        }
    }
}
